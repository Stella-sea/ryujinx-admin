using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ptm.Apm.Ipc;

namespace Ryujinx.Horizon.Services.Ptm.Apm
{
    sealed class ApmIpcServer : IpcServer
    {
        private const int ApmAmMaxSessionsCount = 4;
        private const int ApmSysMaxSessionsCount = 6;
        private const int TotalMaxSessionsCount = ApmAmMaxSessionsCount + ApmSysMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 10;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ptm ApmServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

            _serverManager.RegisterObjectForServer(new Manager(), ServiceName.Encode("apm:am"),  ApmAmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SystemManager(), ServiceName.Encode("apm:sys"), ApmSysMaxSessionsCount);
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
