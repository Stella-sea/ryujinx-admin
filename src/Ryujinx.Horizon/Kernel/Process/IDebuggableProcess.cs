using Ryujinx.Cpu;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Memory;

namespace Ryujinx.Horizon.Kernel.Process
{
    public interface IDebuggableProcess
    {
        IVirtualMemoryManager CpuMemory { get; }
        ulong[] ThreadUids { get; }
        DebugState DebugState { get; }

        void Init(KProcess p);
        void DebugStop();
        void DebugContinue();
        void DebugContinue(KThread thread);
        bool DebugStep(KThread thread);
        KThread GetThread(ulong threadUid);
        bool IsThreadPaused(KThread thread);
        public void DebugInterruptHandler(IExecutionContext ctx);
        void InvalidateCacheRegion(ulong address, ulong size);
    }
}
