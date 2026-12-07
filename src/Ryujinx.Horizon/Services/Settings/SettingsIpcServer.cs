using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Settings.Ipc;

namespace Ryujinx.Horizon.Services.Settings
{
    public sealed class SettingsIpcServer : IpcServer
    {
        private const int SetMaxSessionsCount = 60;
        private const int TotalMaxSessionsCount = SetMaxSessionsCount * 4;
        
        private const int PointerBufferSize = 0x200;
        private const int MaxDomains = 60;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 4;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Settings SettingsServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new SettingsServer(),              ServiceName.Encode("set"),     SetMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new FirmwareDebugSettingsServer(), ServiceName.Encode("set:fd"),  SetMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new FactorySettingsServer(),       ServiceName.Encode("set:cal"), SetMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SystemSettingsServer(),        ServiceName.Encode("set:sys"), SetMaxSessionsCount);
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
