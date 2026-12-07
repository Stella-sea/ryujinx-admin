using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.NetworkInterface.Ipc;

namespace Ryujinx.Horizon.Services.NetworkInterface
{
    public sealed class NifmIpcServer : IpcServer
    {
        private const int NifmAMaxSessionsCount = 2;
        private const int NifmSMaxSessionsCount = 21;
        private const int NifmUMaxSessionsCount = 5;
        private const int TotalMaxSessionsCount = NifmAMaxSessionsCount + NifmSMaxSessionsCount + NifmUMaxSessionsCount;
        
        private const int PointerBufferSize = 0x1F4;
        private const int MaxDomains = 28;
        private const int MaxDomainObjects = 68;
        private const int MaxPortsCount = 3;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Nifm NifmServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new StaticService(), ServiceName.Encode("nifm:a"), NifmAMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new StaticService(), ServiceName.Encode("nifm:s"), NifmSMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new StaticService(), ServiceName.Encode("nifm:u"), NifmUMaxSessionsCount);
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
