using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ethernet.Anif;

namespace Ryujinx.Horizon.Services.Ethernet
{
    sealed class EthernetService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static AnifIpcServer _anifServer;
        
        protected override void Run()
        {
            _anifServer = IpcServer.Create<AnifIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _anifServer.Stop();
        }
    }
}
