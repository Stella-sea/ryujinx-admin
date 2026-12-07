using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Btm
{
    sealed class BtmService : ServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static BtmIpcServer _btmServer;
        
        protected override void Run()
        {
            _btmServer = IpcServer.Create<BtmIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _btmServer.Stop();
        }
    }
}
