using Ryujinx.Horizon.Kernel.Threading;

namespace Ryujinx.Horizon.Kernel.Process
{
    public interface IProcessDebugger
    {
        public string GetGuestStackTrace(KThread thread);
        public string GetCpuRegisterPrintout(KThread thread);
        public void Init(KProcess owner);
    }
}
