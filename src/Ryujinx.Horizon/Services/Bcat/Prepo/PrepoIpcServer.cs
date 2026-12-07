using Ryujinx.Horizon.Sdk.Prepo.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Bcat.Prepo.Ipc;

namespace Ryujinx.Horizon.Services.Bcat.Prepo
{
    sealed class PrepoIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 12;
        private const int TotalMaxSessionsCount = MaxSessionsCount * 4;

        private const int PointerBufferSize = 0x80;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 16;
        private const int MaxPortsCount = 4;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);

        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Bcat PrepoServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new PrepoService(PrepoServicePermissionLevel.Admin),  ServiceName.Encode("prepo:a2"), MaxSessionsCount); // 6.0.0+
            _serverManager.RegisterObjectForServer(new PrepoService(PrepoServicePermissionLevel.Manager), ServiceName.Encode("prepo:m"),  MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new PrepoService(PrepoServicePermissionLevel.User),    ServiceName.Encode("prepo:u"),  MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new PrepoService(PrepoServicePermissionLevel.System),  ServiceName.Encode("prepo:s"),  MaxSessionsCount);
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
