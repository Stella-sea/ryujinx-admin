using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.AppletManager.Caps.Ipc;

namespace Ryujinx.Horizon.Services.AppletManager.Caps
{
    public sealed class CapsIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 8;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 8;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 3;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Am CapsServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new ScreenShotApplicationService(), ServiceName.Encode("caps:su"), MaxSessionsCount);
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
