using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Omm.Omm.Ipc;

namespace Ryujinx.Horizon.Services.Omm.Omm
{
    public sealed class OmmIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 10;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 10;
        private const int MaxDomainObjects = 100;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Omm OmmServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new OperationModeManager(), ServiceName.Encode("omm"), MaxSessionsCount);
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
