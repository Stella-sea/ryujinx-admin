using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Omm.Idle.Ipc;

namespace Ryujinx.Horizon.Services.Omm.Idle
{
    public sealed class IdleIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 8;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 8;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Omm IdleServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new PolicyManagerSystem(), ServiceName.Encode("idle:sys"), MaxSessionsCount);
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
