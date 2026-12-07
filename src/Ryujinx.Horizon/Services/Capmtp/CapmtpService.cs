using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Capmtp
{
    sealed class CapmtpService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static CapmtpIpcServer _capmtpServer;
        
        protected override void Run()
        {
            _capmtpServer = IpcServer.Create<CapmtpIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _capmtpServer.Stop();
        }
    }
}
