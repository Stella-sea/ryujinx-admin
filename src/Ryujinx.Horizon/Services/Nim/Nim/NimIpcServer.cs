using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Nim.Nim.Ipc;

namespace Ryujinx.Horizon.Services.Nim.Nim
{
    public sealed class NimIpcServer : IpcServer
    {
        private const int NimShpMaxSessionsCount = 16;
        private const int NimEcaMaxSessionsCount = 22;
        private const int NimEcasMaxSessionsCount = 1;
        private const int NimMaxSessionsCount = 16;
        private const int TotalMaxSessionsCount = NimShpMaxSessionsCount + NimEcaMaxSessionsCount + NimEcasMaxSessionsCount + NimMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 55;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 4;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Nim NimServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ShopServiceManager(),                   ServiceName.Encode("nim:shp"),  NimShpMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ShopServiceAccessServerInterface(),  ServiceName.Encode("nim:eca"),  NimEcaMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ShopServiceAccessSystemInterface(),     ServiceName.Encode("nim:ecas"), NimEcasMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new NetworkInstallManager(),                ServiceName.Encode("nim"),      NimMaxSessionsCount);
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
