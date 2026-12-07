using Ryujinx.Cpu;
using Ryujinx.Horizon.Kernel.Threading;

namespace Ryujinx.Horizon.Kernel.SupervisorCall
{
    public static class SyscallHandler
    {
        public static void SvcCall(IExecutionContext context, ulong address, int id)
        {
            KThread currentThread = Horizon.CurrentThread;

            if (currentThread.Owner != null &&
                currentThread.GetUserDisableCount() != 0 &&
                currentThread.Owner.PinnedThreads[currentThread.CurrentCore] == null)
            {
                KCriticalSection.Enter();

                currentThread.Owner.PinThread(currentThread);

                currentThread.SetUserInterruptFlag();

                KCriticalSection.Leave();
            }

            if (context.IsAarch32)
            {
                SyscallDispatch.Dispatch32(context, id);
            }
            else
            {
                SyscallDispatch.Dispatch64(context, id);
            }

            currentThread.HandlePostSyscall();
        }
    }
}
