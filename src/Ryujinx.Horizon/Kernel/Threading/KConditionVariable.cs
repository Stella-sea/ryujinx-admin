using Ryujinx.Horizon.Kernel.Common;
using System.Collections.Generic;
using System.Threading;

namespace Ryujinx.Horizon.Kernel.Threading
{
    static class KConditionVariable
    {
        public static void Wait(LinkedList<KThread> threadList, object mutex, long timeout)
        {
            KThread currentThread = Horizon.CurrentThread;

            KCriticalSection.Enter();

            Monitor.Exit(mutex);

            if (currentThread.TerminationRequested)
            {
                currentThread.Reschedule(ThreadSchedState.Runnable);

                currentThread.Withholder = null;

                KCriticalSection.Leave();
            }
            else
            {
                currentThread.Withholder = threadList;

                currentThread.Reschedule(ThreadSchedState.Waiting);
                
                threadList.AddLast(currentThread.WithholderNode);
                
                if (timeout > 0)
                {
                    KTimeManager.ScheduleFutureInvocation(currentThread, timeout);
                }

                KCriticalSection.Leave();

                if (timeout > 0)
                {
                    KTimeManager.UnscheduleFutureInvocation(currentThread);
                }
            }

            Monitor.Enter(mutex);
        }

        public static void NotifyAll(LinkedList<KThread> threadList)
        {
            KCriticalSection.Enter();

            LinkedListNode<KThread> node = threadList.First;

            for (; node != null; node = threadList.First)
            {
                KThread thread = node.Value;

                threadList.Remove(thread.WithholderNode);

                thread.Withholder = null;

                thread.Reschedule(ThreadSchedState.Runnable);
            }

            KCriticalSection.Leave();
        }
    }
}
