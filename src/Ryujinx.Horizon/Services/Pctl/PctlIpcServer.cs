using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Pctl.Ipc;

namespace Ryujinx.Horizon.Services.Pctl
{
    public sealed class PctlIpcServer : IpcServer
    {
        private const int PctlMaxSessionsCount = 6;
        private const int PctlSMaxSessionsCount = 8;
        private const int PctlAMaxSessionsCount = 1;
        private const int PctlRMaxSessionsCount = 1;
        private const int TotalMaxSessionsCount = PctlMaxSessionsCount + PctlSMaxSessionsCount + PctlAMaxSessionsCount + PctlRMaxSessionsCount;
        
        private const int PointerBufferSize = 0x80;
        private const int MaxDomains = 32;
        private const int MaxDomainObjects = 40;
        private const int MaxPortsCount = 4;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Pctl PctlServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ParentalControlServiceFactory(0x303),  ServiceName.Encode("pctl"),   PctlMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ParentalControlServiceFactory(0x838E), ServiceName.Encode("pctl:s"), PctlSMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ParentalControlServiceFactory(0x83BE), ServiceName.Encode("pctl:a"), PctlAMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ParentalControlServiceFactory(0x8040), ServiceName.Encode("pctl:r"), PctlRMaxSessionsCount);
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
