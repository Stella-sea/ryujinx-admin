using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Pctl
{
    sealed class PctlService : ServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static PctlIpcServer _ptclServer;
        
        protected override void Run()
        {
            _ptclServer = IpcServer.Create<PctlIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _ptclServer.Stop();
        }
    }
}
