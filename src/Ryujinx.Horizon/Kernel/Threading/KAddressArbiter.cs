using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Results;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Ryujinx.Horizon.Kernel.Threading
{
    public class KAddressArbiter
    {
        private const int HasListenersMask = 0x40000000;

        private readonly Dictionary<ulong, List<KThread>> _condVarThreads;
        private readonly Dictionary<ulong, List<KThread>> _arbiterThreads;
        private readonly ByDynamicPriority _byDynamicPriority;

        public KAddressArbiter()
        {
            _condVarThreads = [];
            _arbiterThreads = [];
            _byDynamicPriority = new ByDynamicPriority();
        }

        public Result ArbitrateLock(int ownerHandle, ulong mutexAddress, int requesterHandle)
        {
            KThread currentThread = Horizon.CurrentThread;

            KCriticalSection.Enter();

            if (currentThread.TerminationRequested)
            {
                KCriticalSection.Leave();

                return KernelResult.ThreadTerminating;
            }

            currentThread.SignaledObj = null;
            currentThread.ObjSyncResult = Result.Success;

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (!KernelTransfer.UserToKernel(out int mutexValue, mutexAddress))
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidMemState;
            }

            if (mutexValue != (ownerHandle | HasListenersMask))
            {
                KCriticalSection.Leave();

                return Result.Success;
            }

            KThread mutexOwner = currentProcess.HandleTable.GetObject<KThread>(ownerHandle);

            if (mutexOwner == null)
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidHandle;
            }

            currentThread.MutexAddress = mutexAddress;
            currentThread.ThreadHandleForUserMutex = requesterHandle;

            mutexOwner.AddMutexWaiter(currentThread);

            currentThread.Reschedule(ThreadSchedState.Waiting);

            KCriticalSection.Leave();
            KCriticalSection.Enter();

            currentThread.MutexOwner?.RemoveMutexWaiter(currentThread);

            KCriticalSection.Leave();

            return currentThread.ObjSyncResult;
        }

        public Result ArbitrateUnlock(ulong mutexAddress)
        {
            KCriticalSection.Enter();

            KThread currentThread = Horizon.CurrentThread;

            (int mutexValue, KThread newOwnerThread) = MutexUnlock(currentThread, mutexAddress);

            Result result = Result.Success;

            if (!KernelTransfer.KernelToUser(mutexAddress, mutexValue))
            {
                result = KernelResult.InvalidMemState;
            }

            if (result != Result.Success && newOwnerThread != null)
            {
                newOwnerThread.SignaledObj = null;
                newOwnerThread.ObjSyncResult = result;
            }

            KCriticalSection.Leave();

            return result;
        }

        public Result WaitProcessWideKeyAtomic(ulong mutexAddress, ulong condVarAddress, int threadHandle, long timeout)
        {
            KCriticalSection.Enter();

            KThread currentThread = Horizon.CurrentThread;

            currentThread.SignaledObj = null;
            currentThread.ObjSyncResult = KernelResult.TimedOut;

            if (currentThread.TerminationRequested)
            {
                KCriticalSection.Leave();

                return KernelResult.ThreadTerminating;
            }

            (int mutexValue, _) = MutexUnlock(currentThread, mutexAddress);

            KernelTransfer.KernelToUser(condVarAddress, 1);

            if (!KernelTransfer.KernelToUser(mutexAddress, mutexValue))
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidMemState;
            }

            currentThread.MutexAddress = mutexAddress;
            currentThread.ThreadHandleForUserMutex = threadHandle;

            if (_condVarThreads.TryGetValue(condVarAddress, out List<KThread> threads))
            {
                int i = 0;

                if (threads.Count > 0)
                {
                    i = threads.BinarySearch(currentThread, _byDynamicPriority);
                    if (i < 0) i = ~i;
                }
                
                threads.Insert(i, currentThread);
            }
            else
            {
                _condVarThreads.Add(condVarAddress, [currentThread]);
            }

            if (timeout != 0)
            {
                currentThread.Reschedule(ThreadSchedState.Waiting);

                if (timeout > 0)
                {
                    KTimeManager.ScheduleFutureInvocation(currentThread, timeout);
                }
            }

            KCriticalSection.Leave();

            if (timeout > 0)
            {
                KTimeManager.UnscheduleFutureInvocation(currentThread);
            }

            KCriticalSection.Enter();

            currentThread.MutexOwner?.RemoveMutexWaiter(currentThread);

            _condVarThreads[condVarAddress].Remove(currentThread);

            KCriticalSection.Leave();

            return currentThread.ObjSyncResult;
        }

        private static (int, KThread) MutexUnlock(KThread currentThread, ulong mutexAddress)
        {
            KThread newOwnerThread = currentThread.RelinquishMutex(mutexAddress, out int count);

            int mutexValue = 0;

            if (newOwnerThread != null)
            {
                mutexValue = newOwnerThread.ThreadHandleForUserMutex;

                if (count >= 2)
                {
                    mutexValue |= HasListenersMask;
                }

                newOwnerThread.SignaledObj = null;
                newOwnerThread.ObjSyncResult = Result.Success;

                newOwnerThread.ReleaseAndResume();
            }

            return (mutexValue, newOwnerThread);
        }

        public void SignalProcessWideKey(ulong address, int count)
        {
            KCriticalSection.Enter();

            int validThreads = 0;
            _condVarThreads.TryGetValue(address, out List<KThread> threads);

            if (threads is not null && threads.Count > 0)
            {
                validThreads = WakeThreads(threads, count, TryAcquireMutex);
            }
            
            if (validThreads == 0)
            {
                KernelTransfer.KernelToUser(address, 0);
            }

            KCriticalSection.Leave();
        }

        private static void TryAcquireMutex(KThread requester)
        {
            ulong address = requester.MutexAddress;

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (!currentProcess.CpuMemory.IsMapped(address))
            {
                // Invalid address.
                requester.SignaledObj = null;
                requester.ObjSyncResult = KernelResult.InvalidMemState;

                return;
            }

            ref int mutexRef = ref currentProcess.CpuMemory.GetRef<int>(address);

            int mutexValue, newMutexValue;

            do
            {
                mutexValue = mutexRef;

                if (mutexValue != 0)
                {
                    // Update value to indicate there is a mutex waiter now.
                    newMutexValue = mutexValue | HasListenersMask;
                }
                else
                {
                    // No thread owning the mutex, assign to requesting thread.
                    newMutexValue = requester.ThreadHandleForUserMutex;
                }
            }
            while (Interlocked.CompareExchange(ref mutexRef, newMutexValue, mutexValue) != mutexValue);

            if (mutexValue == 0)
            {
                // We now own the mutex.
                requester.SignaledObj = null;
                requester.ObjSyncResult = Result.Success;

                requester.ReleaseAndResume();

                return;
            }

            mutexValue &= ~HasListenersMask;

            KThread mutexOwner = currentProcess.HandleTable.GetObject<KThread>(mutexValue);

            if (mutexOwner != null)
            {
                // Mutex already belongs to another thread, wait for it.
                mutexOwner.AddMutexWaiter(requester);
            }
            else
            {
                // Invalid mutex owner.
                requester.SignaledObj = null;
                requester.ObjSyncResult = KernelResult.InvalidHandle;

                requester.ReleaseAndResume();
            }
        }

        public Result WaitForAddressIfEqual(ulong address, int value, long timeout)
        {
            KThread currentThread = Horizon.CurrentThread;

            KCriticalSection.Enter();

            if (currentThread.TerminationRequested)
            {
                KCriticalSection.Leave();

                return KernelResult.ThreadTerminating;
            }

            currentThread.SignaledObj = null;
            currentThread.ObjSyncResult = KernelResult.TimedOut;

            if (!KernelTransfer.UserToKernel(out int currentValue, address))
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidMemState;
            }

            if (currentValue == value)
            {
                if (timeout == 0)
                {
                    KCriticalSection.Leave();

                    return KernelResult.TimedOut;
                }

                currentThread.MutexAddress = address;
                currentThread.WaitingInArbitration = true;
                
                if (_arbiterThreads.TryGetValue(address, out List<KThread> threads))
                {
                    int i = 0;

                    if (threads.Count > 0)
                    {
                        i = threads.BinarySearch(currentThread, _byDynamicPriority);
                        if (i < 0) i = ~i;
                    }
                
                    threads.Insert(i, currentThread);
                }
                else
                {
                    _arbiterThreads.Add(address, [currentThread]);
                }
                
                currentThread.Reschedule(ThreadSchedState.Waiting);

                if (timeout > 0)
                {
                    KTimeManager.ScheduleFutureInvocation(currentThread, timeout);
                }

                KCriticalSection.Leave();

                if (timeout > 0)
                {
                    KTimeManager.UnscheduleFutureInvocation(currentThread);
                }

                KCriticalSection.Enter();

                if (currentThread.WaitingInArbitration)
                {
                    _arbiterThreads[address].Remove(currentThread);

                    currentThread.WaitingInArbitration = false;
                }

                KCriticalSection.Leave();

                return currentThread.ObjSyncResult;
            }

            KCriticalSection.Leave();

            return KernelResult.InvalidState;
        }

        public Result WaitForAddressIfLessThan(ulong address, int value, bool shouldDecrement, long timeout)
        {
            KThread currentThread = Horizon.CurrentThread;

            KCriticalSection.Enter();

            if (currentThread.TerminationRequested)
            {
                KCriticalSection.Leave();

                return KernelResult.ThreadTerminating;
            }

            currentThread.SignaledObj = null;
            currentThread.ObjSyncResult = KernelResult.TimedOut;

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (!KernelTransfer.UserToKernel(out int currentValue, address))
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidMemState;
            }

            if (shouldDecrement)
            {
                currentValue = Interlocked.Decrement(ref currentProcess.CpuMemory.GetRef<int>(address)) + 1;
            }

            if (currentValue < value)
            {
                if (timeout == 0)
                {
                    KCriticalSection.Leave();

                    return KernelResult.TimedOut;
                }

                currentThread.MutexAddress = address;
                currentThread.WaitingInArbitration = true;
                
                if (_arbiterThreads.TryGetValue(address, out List<KThread> threads))
                {
                    int i = 0;

                    if (threads.Count > 0)
                    {
                        i = threads.BinarySearch(currentThread, _byDynamicPriority);
                        if (i < 0) i = ~i;
                    }
                
                    threads.Insert(i, currentThread);
                }
                else
                {
                    _arbiterThreads.Add(address, [currentThread]);
                }
                
                currentThread.Reschedule(ThreadSchedState.Waiting);

                if (timeout > 0)
                {
                    KTimeManager.ScheduleFutureInvocation(currentThread, timeout);
                }

                KCriticalSection.Leave();

                if (timeout > 0)
                {
                    KTimeManager.UnscheduleFutureInvocation(currentThread);
                }

                KCriticalSection.Enter();

                if (currentThread.WaitingInArbitration)
                {
                    _arbiterThreads[address].Remove(currentThread);

                    currentThread.WaitingInArbitration = false;
                }

                KCriticalSection.Leave();

                return currentThread.ObjSyncResult;
            }

            KCriticalSection.Leave();

            return KernelResult.InvalidState;
        }

        public Result Signal(ulong address, int count)
        {
            KCriticalSection.Enter();

            WakeArbiterThreads(address, count);

            KCriticalSection.Leave();

            return Result.Success;
        }

        public Result SignalAndIncrementIfEqual(ulong address, int value, int count)
        {
            KCriticalSection.Enter();

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (!currentProcess.CpuMemory.IsMapped(address))
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidMemState;
            }

            ref int valueRef = ref currentProcess.CpuMemory.GetRef<int>(address);

            int currentValue;

            do
            {
                currentValue = valueRef;

                if (currentValue != value)
                {
                    KCriticalSection.Leave();

                    return KernelResult.InvalidState;
                }
            }
            while (Interlocked.CompareExchange(ref valueRef, currentValue + 1, currentValue) != currentValue);

            WakeArbiterThreads(address, count);

            KCriticalSection.Leave();

            return Result.Success;
        }

        public Result SignalAndModifyIfEqual(ulong address, int value, int count)
        {
            KCriticalSection.Enter();

            int addend;

            // The value is decremented if the number of threads waiting is less
            // or equal to the Count of threads to be signaled, or Count is zero
            // or negative. It is incremented if there are no threads waiting.
            int waitingCount = 0;
            
            if (_arbiterThreads.TryGetValue(address, out List<KThread> threads))
            {
                waitingCount = threads.Count;
            }
            

            if (waitingCount > 0)
            {
                if (count <= 0)
                {
                    addend = -2;
                }
                else if (waitingCount < count)
                {
                    addend = -1;
                }
                else
                {
                    addend = 0;
                }
            }
            else
            {
                addend = 1;
            }

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (!currentProcess.CpuMemory.IsMapped(address))
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidMemState;
            }

            ref int valueRef = ref currentProcess.CpuMemory.GetRef<int>(address);

            int currentValue;

            do
            {
                currentValue = valueRef;

                if (currentValue != value)
                {
                    KCriticalSection.Leave();

                    return KernelResult.InvalidState;
                }
            }
            while (Interlocked.CompareExchange(ref valueRef, currentValue + addend, currentValue) != currentValue);

            WakeArbiterThreads(address, count);

            KCriticalSection.Leave();

            return Result.Success;
        }

        private void WakeArbiterThreads(ulong address, int count)
        {
            static void RemoveArbiterThread(KThread thread)
            {
                thread.SignaledObj = null;
                thread.ObjSyncResult = Result.Success;

                thread.ReleaseAndResume();

                thread.WaitingInArbitration = false;
            }

            _arbiterThreads.TryGetValue(address, out List<KThread> threads);

            if (threads is not null && threads.Count > 0)
            {
                WakeThreads(threads, count, RemoveArbiterThread);
            }
        }

        private static int WakeThreads(
            List<KThread> threads,
            int count,
            Action<KThread> removeCallback)
        {
            int validCount = count > 0 ? Math.Min(count, threads.Count) : threads.Count;

            for (int i = 0; i < validCount; i++)
            {
                KThread thread = threads[i];
                removeCallback(thread);
            }
            
            threads.RemoveRange(0, validCount);

            return validCount;
        }
        
        private class ByDynamicPriority : IComparer<KThread>
        {
            public int Compare(KThread x, KThread y)
            {
                return x!.DynamicPriority.CompareTo(y!.DynamicPriority);
            }
        }
    }
}
