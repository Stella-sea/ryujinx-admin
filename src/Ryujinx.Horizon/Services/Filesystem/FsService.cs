using LibHac;
using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Filesystem
{
    public sealed class FsService : KernelServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static FsIpcServer _fsServer;
        
        public static HorizonClient FsClient { get; set; }
        
        protected override void Run()
        {
            _fsServer = IpcServer.Create<FsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _fsServer.Stop();
        }
    }
}
