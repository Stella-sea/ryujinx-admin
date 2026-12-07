using Ryujinx.Horizon.Sdk.Erpt;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Erpt.Erpt
{
    sealed class ErptIpcServer : IpcServer
    {
        private const int ErptRMaxSessionsCount = 5;
        private const int ErptCMaxSessionsCount = 10;
        private const int TotalMaxSessionsCount = ErptRMaxSessionsCount + ErptCMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 15;
        private const int MaxDomainObjects = 107;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ErptServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Erpt ErptServer}";
            
            _serverManager = new ErptServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)ErptPortIndex.Session, ServiceName.Encode("erpt:r"), ErptRMaxSessionsCount);
            _serverManager.RegisterServer((int)ErptPortIndex.Context, ServiceName.Encode("erpt:c"), ErptCMaxSessionsCount);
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
