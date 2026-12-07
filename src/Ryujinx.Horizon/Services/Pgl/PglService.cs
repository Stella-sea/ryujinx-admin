using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Pgl
{
    sealed class PglService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static PglIpcServer _pglServer;
        
        protected override void Run()
        {
            _pglServer = IpcServer.Create<PglIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _pglServer.Stop();
        }
    }
}
