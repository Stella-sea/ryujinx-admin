using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Pcie
{
    sealed class PcieService : BootServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static PcieIpcServer _pcieServer;
        
        protected override void Run()
        {
            _pcieServer = IpcServer.Create<PcieIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _pcieServer.Stop();
        }
    }
}
