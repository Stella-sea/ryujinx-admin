using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Bluetooth.Ipc;

namespace Ryujinx.Horizon.Services.Bluetooth
{
    public sealed class BluetoothIpcServer : IpcServer
    {
        private const int BtMaxSessionsCount = 30;
        private const int TotalMaxSessionsCount = BtMaxSessionsCount * 2;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 30;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Bluetooth BluetoothServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new BluetoothUser(),   ServiceName.Encode("bt"),    BtMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new BluetoothDriver(), ServiceName.Encode("btdrv"), BtMaxSessionsCount);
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
