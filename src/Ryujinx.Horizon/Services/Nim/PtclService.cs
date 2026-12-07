using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Nim.Nim;
using Ryujinx.Horizon.Services.Nim.Ntc;

namespace Ryujinx.Horizon.Services.Nim
{
    sealed class NimService : ServiceBase, IService
    {
        public static int ServiceCount => 2;
        
        private static NimIpcServer _nimServer;
        private static NtcIpcServer _ntcServer;
        
        protected override void Run()
        {
            _nimServer = IpcServer.Create<NimIpcServer>(this);
            _ntcServer = IpcServer.Create<NtcIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _nimServer.Stop();
            _ntcServer.Stop();
        }
    }
}
