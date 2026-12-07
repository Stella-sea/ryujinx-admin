using LibHac;
using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.ProcessManager
{
    public sealed class ProcessManagerService : KernelServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static ProcessManagerIpcServer _processManagerServer;
        
        public static HorizonClient PmClient { get; set; }
        
        protected override void Run()
        {
            _processManagerServer = IpcServer.Create<ProcessManagerIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _processManagerServer.Stop();
        }
    }
}
