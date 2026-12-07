using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Pcie.Ipc;

namespace Ryujinx.Horizon.Services.Pcie
{
    public sealed class PcieIpcServer : IpcServer
    {
        private const int PcieMaxSessionsCount = 3;
        private const int PcieLogMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = PcieMaxSessionsCount + PcieLogMaxSessionsCount;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 11;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Pcie PcieServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new Manager(),         ServiceName.Encode("pcie"),     PcieMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new LoggedStateManager(),  ServiceName.Encode("pcie:log"), PcieLogMaxSessionsCount);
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
