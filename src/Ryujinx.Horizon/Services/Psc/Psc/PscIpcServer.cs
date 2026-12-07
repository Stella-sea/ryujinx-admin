using Ryujinx.Horizon.Sdk.Psc;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Psc.Psc
{
    sealed class PscIpcServer : IpcServer
    {
        private const int PscCMaxSessionsCount = 1;
        private const int PscMMaxSessionsCount = 50;
        private const int PscLMaxSessionsCount = 5;
        private const int TotalMaxSessionsCount = PscCMaxSessionsCount + PscMMaxSessionsCount + PscLMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 56;
        private const int MaxDomainObjects = 200;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Psc PscServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)PscPortIndex.Control, ServiceName.Encode("psc:c"), PscCMaxSessionsCount);
            _serverManager.RegisterServer((int)PscPortIndex.Manager, ServiceName.Encode("psc:m"), PscMMaxSessionsCount);
            _serverManager.RegisterServer((int)PscPortIndex.Lock,    ServiceName.Encode("psc:l"), PscLMaxSessionsCount); // 9.0.0+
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
