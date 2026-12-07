using Ryujinx.Horizon.Sdk.Nsd.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Sockets.Nsd.Ipc;

namespace Ryujinx.Horizon.Services.Sockets.Nsd
{
    public sealed class NsdIpcServer : IpcServer
    {
        private const int NsdAMaxSessionsCount = 5;
        private const int NsdUMaxSessionsCount = 20;
        private const int TotalMaxSessionsCount = NsdAMaxSessionsCount + NsdUMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 50;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Sockets NsdServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new Manager(NsdServicePermissionLevel.Admin), ServiceName.Encode("nsd:a"), NsdAMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Manager(NsdServicePermissionLevel.User),  ServiceName.Encode("nsd:u"), NsdUMaxSessionsCount);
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
