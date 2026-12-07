using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Hid.Hid.Ipc;
using Ryujinx.Horizon.Services.Hid.Irsensor.Ipc;

namespace Ryujinx.Horizon.Services.Hid.Hid
{
    public sealed class HidIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 100;
        private const int TotalMaxSessionsCount = MaxSessionsCount * 5;
        
        private const int PointerBufferSize = 0x200;
        private const int MaxDomains = 100;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 5;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Hid HidServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new HidServer(),            ServiceName.Encode("hid"),     MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new HidSystemServer(),      ServiceName.Encode("hid:sys"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new HidDebugServer(),       ServiceName.Encode("hid:dbg"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new IrSensorServer(),       ServiceName.Encode("irs"),     MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new IrSensorSystemServer(), ServiceName.Encode("irs:sys"), MaxSessionsCount);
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
