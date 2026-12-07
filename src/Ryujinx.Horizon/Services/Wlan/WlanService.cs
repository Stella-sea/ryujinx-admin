using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Wlan.Anif;
using Ryujinx.Horizon.Services.Wlan.Wlan;

namespace Ryujinx.Horizon.Services.Wlan
{
    sealed class WlanService : ServiceBase, IService
    {
        public static int ServiceCount => 2;

        private static WlanIpcServer _wlanServer;
        private static AnifIpcServer _anifServer;
        
        protected override void Run()
        {
            _wlanServer = IpcServer.Create<WlanIpcServer>(this);
            _anifServer = IpcServer.Create<AnifIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _wlanServer.Stop();
            _anifServer.Stop();
        }
    }
}
