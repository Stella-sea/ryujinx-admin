using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Sdk.Ncm.Impl;
using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Ncm
{
    public sealed class NcmService : KernelServiceBase, IService
    {
        public static int ServiceCount => 2;
        
        private static NcmIpcServer _ncmServer;
        private static LrIpcServer _lrServer;
        
        public static ContentManager ContentManager {get; private set;}

        public static void InitContentManager(VirtualFileSystem virtualFileSystem)
        {
            ContentManager = new(virtualFileSystem);
            ContentManager.LoadEntries();
        }
        
        protected override void Run()
        {
            ContentManager.LoadEntries();
            
            _ncmServer = IpcServer.Create<NcmIpcServer>(this);
            _lrServer = IpcServer.Create<LrIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _ncmServer.Stop();
            _lrServer.Stop();
        }
    }
}
