using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Glue.Pl.Ipc;

namespace Ryujinx.Horizon.Services.Glue.Pl
{
    sealed class PlIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 5;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 5;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Glue PlServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new PlatformSharedResourceManager(), ServiceName.Encode("pl:u"), MaxSessionsCount);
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
