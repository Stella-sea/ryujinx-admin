using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Npns
{
    sealed class NpnsService : ServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static NpnsIpcServer _npnsServer;
        
        protected override void Run()
        {
            _npnsServer = IpcServer.Create<NpnsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _npnsServer.Stop();
        }
    }
}
