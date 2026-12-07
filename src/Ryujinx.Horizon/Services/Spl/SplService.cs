using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Spl
{
    sealed class SplService : KernelServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static SplIpcServer _splServer;
        
        protected override void Run()
        {
            _splServer = IpcServer.Create<SplIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _splServer.Stop();
        }
    }
}
