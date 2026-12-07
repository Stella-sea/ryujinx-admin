using System.Threading;

namespace Ryujinx.Horizon.Kernel.Threading
{
    public static class KCriticalSection
    {
        private static int _recursionCount;

        // type is not Lock due to Monitor class usage
        public static object Lock { get; } = new();

        public static void Enter()
        {
            Monitor.Enter(Lock);

            _recursionCount++;
        }

        public static void Leave()
        {
            if (_recursionCount == 0)
            {
                return;
            }

            if (--_recursionCount == 0)
            {
                ulong scheduledCoresMask = KScheduler.SelectThreads();

                Monitor.Exit(Lock);

                KThread currentThread = Horizon.CurrentThread;
                bool isCurrentThreadSchedulable = currentThread is { IsSchedulable: true };
                if (isCurrentThreadSchedulable)
                {
                    KScheduler.EnableScheduling(scheduledCoresMask);
                }
                else
                {
                    KScheduler.EnableSchedulingFromForeignThread(scheduledCoresMask);

                    // If the thread exists but is not schedulable, we still want to suspend
                    // it if it's not runnable. That allows the kernel to still block HLE threads
                    // even if they are not scheduled on guest cores.
                    if (currentThread is { IsSchedulable: false, Context.Running: true})
                    {
                        currentThread.SchedulerWaitEvent.Wait();
                    }
                }
            }
            else
            {
                Monitor.Exit(Lock);
            }
        }
    }
}
