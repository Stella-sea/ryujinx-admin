using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Settings.Ipc;

namespace Ryujinx.Horizon.Services.ETicket.Ndrm
{
    public sealed class NdrmIpcServer : IpcServer
    {
        private const int NdrmLuMaxSessionsCount = 3;
        private const int NdrmLaMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = NdrmLuMaxSessionsCount + NdrmLaMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 5;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{ETicket NdrmServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new SettingsServer(),              ServiceName.Encode("ndrm:lu"), NdrmLuMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new FirmwareDebugSettingsServer(), ServiceName.Encode("ndrm:la"), NdrmLaMaxSessionsCount);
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
