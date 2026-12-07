using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Loader
{
    sealed class LoaderService : KernelServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static LoaderIpcServer _loaderServer;
        
        protected override void Run()
        {
            _loaderServer = IpcServer.Create<LoaderIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _loaderServer.Stop();
        }
    }
}
