using Ryujinx.Common;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using System;
using System.Buffers;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Kernel.Common
{
    public abstract class KSynchronizationObject : KAutoObject
    {
        private static readonly ObjectPool<LinkedListNode<KThread>> _nodePool = new(() => new LinkedListNode<KThread>(null));
        
        public LinkedList<KThread> WaitingThreads { get; } = [];

        public LinkedListNode<KThread> LinkThread(KThread thread)
        {
            LinkedListNode<KThread> node = _nodePool.Allocate();
            node.Value = thread;
            WaitingThreads.AddLast(node);
            return node;
        }

        public void UnlinkThread(LinkedListNode<KThread> node)
        {
            WaitingThreads.Remove(node);
            _nodePool.Release(node);
        }

        public virtual bool IsSignaled()
        {
            return false;
        }

        public void NotifyAvailable()
        {
            NotifyAvailable(this);
        }
        
        public static Result Wait(Span<KSynchronizationObject> syncObjs, long timeout, out int handleIndex)
        {
            handleIndex = 0;

            Result result = KernelResult.TimedOut;

            KCriticalSection.Enter();

            // Check if objects are already signaled before waiting.
            for (int index = 0; index < syncObjs.Length; index++)
            {
                if (!syncObjs[index].IsSignaled())
                {
                    continue;
                }

                handleIndex = index;

                KCriticalSection.Leave();

                return Result.Success;
            }

            if (timeout == 0)
            {
                KCriticalSection.Leave();

                return result;
            }

            KThread currentThread = Horizon.CurrentThread;

            if (currentThread.TerminationRequested)
            {
                result = KernelResult.ThreadTerminating;
            }
            else if (currentThread.SyncCancelled)
            {
                currentThread.SyncCancelled = false;

                result = KernelResult.Cancelled;
            }
            else
            {
                LinkedListNode<KThread>[] syncNodesArray = ArrayPool<LinkedListNode<KThread>>.Shared.Rent(syncObjs.Length);

                Span<LinkedListNode<KThread>> syncNodes = syncNodesArray.AsSpan(0, syncObjs.Length);

                for (int index = 0; index < syncObjs.Length; index++)
                {
                    syncNodes[index] = syncObjs[index].LinkThread(currentThread);
                }

                currentThread.WaitingSync = true;
                currentThread.SignaledObj = null;
                currentThread.ObjSyncResult = result;

                currentThread.Reschedule(ThreadSchedState.Waiting);

                if (timeout > 0)
                { 
                    KTimeManager.ScheduleFutureInvocation(currentThread, timeout);
                }

                KCriticalSection.Leave();

                currentThread.WaitingSync = false;

                if (timeout > 0)
                {
                    KTimeManager.UnscheduleFutureInvocation(currentThread);
                }

                KCriticalSection.Enter();

                result = currentThread.ObjSyncResult;

                handleIndex = -1;

                for (int index = 0; index < syncObjs.Length; index++)
                {
                    syncObjs[index].UnlinkThread(syncNodes[index]);

                    if (syncObjs[index] == currentThread.SignaledObj)
                    {
                        handleIndex = index;
                    }
                }

                ArrayPool<LinkedListNode<KThread>>.Shared.Return(syncNodesArray, true);
            }

            KCriticalSection.Leave();

            return result;
        }

        public static void NotifyAvailable(KSynchronizationObject syncObj)
        {
            KCriticalSection.Enter();

            if (syncObj.IsSignaled())
            {
                LinkedListNode<KThread> node = syncObj.WaitingThreads.First;

                while (node != null)
                {
                    KThread thread = node.Value;

                    if ((thread.SchedFlags & ThreadSchedState.LowMask) == ThreadSchedState.Waiting)
                    {
                        thread.SignaledObj = syncObj;
                        thread.ObjSyncResult = Result.Success;

                        thread.Reschedule(ThreadSchedState.Runnable);
                    }

                    node = node.Next;
                }
            }

            KCriticalSection.Leave();
        }
    }
}
