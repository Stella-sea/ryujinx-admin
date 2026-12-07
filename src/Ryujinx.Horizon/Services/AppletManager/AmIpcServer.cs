using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.AppletManager.Am.Ipc;
using Ryujinx.Horizon.Services.AppletManager.Apm.Ipc;

namespace Ryujinx.Horizon.Services.AppletManager
{
    public sealed class AmIpcServer : IpcServer
    {
        private const int AppletOEMaxSessionsCount = 60;
        private const int AppletAEMaxSessionsCount = 60;
        private const int ApmMaxSessionsCount = 4;
        private const int TotalMaxSessionsCount = AppletOEMaxSessionsCount + AppletAEMaxSessionsCount + ApmMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 100;
        private const int MaxDomainObjects = 1000;
        private const int MaxPortsCount = 3;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Am AmServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ApmManager(),                       ServiceName.Encode("apm"),      ApmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new AllSystemAppletProxiesService(), ServiceName.Encode("appletAE"), AppletAEMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ApplicationProxyService(),       ServiceName.Encode("appletOE"), AppletOEMaxSessionsCount);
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
