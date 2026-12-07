using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Glue.Notification.Ipc;

namespace Ryujinx.Horizon.Services.Glue.Notification
{
    sealed class NotificationIpcServer : IpcServer
    {
        private const int NotifAMaxSessionsCount = 1;
        private const int NotifSMaxSessionsCount = 9;
        private const int MaxSessionsCount = NotifAMaxSessionsCount + NotifSMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 10;
        private const int MaxDomainObjects = 50;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Glue NotificationServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);
            
#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new NotificationServicesForApplication(), ServiceName.Encode("notif:a"), NotifAMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new NotificationServices(),               ServiceName.Encode("notif:s"), NotifSMaxSessionsCount);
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
