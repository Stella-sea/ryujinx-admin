using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.NvnFlinger.Ipc;

namespace Ryujinx.Horizon.Services.NvnFlinger
{
    public sealed class NvnFlingerIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 30;

        private const int PointerBufferSize = 0x3000;
        private const int MaxDomains = 30;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{NvnFlinger NvnFlingerServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new HOSBinderDriver(), ServiceName.Encode("dispdrv"), MaxSessionsCount);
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
