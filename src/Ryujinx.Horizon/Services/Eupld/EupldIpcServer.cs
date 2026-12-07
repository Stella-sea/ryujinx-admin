using Ryujinx.Horizon.Sdk.Eupld;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Eupld
{
    sealed class EupldIpcServer : IpcServer
    {
        private const int EupldRMaxSessionsCount = 3;
        private const int EupldCMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = EupldRMaxSessionsCount + EupldCMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 5;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private EupldServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Eupld EupldServer}";
            
            _serverManager = new EupldServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)EupldPortIndex.Request, ServiceName.Encode("eupld:r"), EupldRMaxSessionsCount);
            _serverManager.RegisterServer((int)EupldPortIndex.Control, ServiceName.Encode("eupld:c"), EupldCMaxSessionsCount);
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
