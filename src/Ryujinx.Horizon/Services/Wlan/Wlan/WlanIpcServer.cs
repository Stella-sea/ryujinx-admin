using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Wlan.Wlan.Ipc;

namespace Ryujinx.Horizon.Services.Wlan.Wlan
{
    sealed class WlanIpcServer : IpcServer
    {
        private const int WlanMaxSessionsCount = 30;
        private const int WlanPMaxSessionsCount = 30;
        private const int TotalMaxSessionsCount = WlanMaxSessionsCount + WlanPMaxSessionsCount;

        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 16;
        private const int MaxDomainObjects = 10;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Wlan WlanServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new GeneralServiceCreator(),  ServiceName.Encode("wlan"),     WlanMaxSessionsCount);      // 15.0.0+
            _serverManager.RegisterObjectForServer(new PrivateServiceCreator(),  ServiceName.Encode("wlan:p"),   WlanPMaxSessionsCount);     // 15.0.0+
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            _serverManager.ServiceRequests();
        }

        public override void Stop()
        {
            _serverManager.RequestStopProcessing();
        }

        protected override void Close()
        {
            _serverManager.Dispose();
        }
    }
}
