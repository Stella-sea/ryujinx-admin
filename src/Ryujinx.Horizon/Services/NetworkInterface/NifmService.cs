using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.NetworkInterface
{
    sealed class NifmService : ServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static NifmIpcServer _nifmServer;
        
        protected override void Run()
        {
            _nifmServer = IpcServer.Create<NifmIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _nifmServer.Stop();
        }
    }
}
