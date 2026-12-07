using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Ro
{
    sealed class RoService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static RoIpcServer _roServer;
        
        protected override void Run()
        {
            _roServer = IpcServer.Create<RoIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _roServer.Stop();
        }
    }
}
