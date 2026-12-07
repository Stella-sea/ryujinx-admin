using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.LogManager
{
    sealed class LmService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static LmIpcServer _lmServer;
        
        protected override void Run()
        {
            _lmServer = IpcServer.Create<LmIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _lmServer.Stop();
        }
    }
}
