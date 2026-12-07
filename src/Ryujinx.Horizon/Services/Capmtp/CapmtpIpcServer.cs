using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ethernet.Anif.Ipc;

namespace Ryujinx.Horizon.Services.Capmtp
{
    public sealed class CapmtpIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 2;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 2;
        private const int MaxDomainObjects = 2;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Capmtp CapmtpServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new SfDriverServiceCreator(), ServiceName.Encode("capmtp"), MaxSessionsCount);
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
