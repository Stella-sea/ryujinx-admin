using Ryujinx.Horizon.Sdk.Npns;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Npns
{
    sealed class NpnsIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 30;
        private const int TotalMaxSessionsCount = MaxSessionsCount * 3;

        private const int PointerBufferSize = 0x100;
        private const int MaxDomains = 90;
        private const int MaxDomainObjects = 28;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private NpnsServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Npns NpnsServer}";
            
            _serverManager = new NpnsServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)NpnsPortIndex.User,   ServiceName.Encode("npns:u"), MaxSessionsCount);
            _serverManager.RegisterServer((int)NpnsPortIndex.System, ServiceName.Encode("npns:s"), MaxSessionsCount);
            _serverManager.RegisterServer((int)NpnsPortIndex.Admin,  ServiceName.Encode("npns:a"), MaxSessionsCount);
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
