using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Fatal
{
    sealed class FatalService : ServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static FatalIpcServer _fatalServer;
        
        protected override void Run()
        {
            _fatalServer = IpcServer.Create<FatalIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _fatalServer.Stop();
        }
    }
}
