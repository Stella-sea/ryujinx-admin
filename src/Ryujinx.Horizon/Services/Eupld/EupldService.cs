using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Eupld
{
    sealed class EupldService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static EupldIpcServer _eupldServer;
        
        protected override void Run()
        {
            _eupldServer = IpcServer.Create<EupldIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _eupldServer.Stop();
        }
    }
}
