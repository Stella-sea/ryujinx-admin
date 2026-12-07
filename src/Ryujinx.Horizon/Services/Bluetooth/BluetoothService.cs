using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Bluetooth
{
    sealed class BluetoothService : ServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static BluetoothIpcServer _bluetoothServer;
        
        protected override void Run()
        {
            // Real bt runs on the service main thread, but we just keep it consistent
            // with our other services
            _bluetoothServer = IpcServer.Create<BluetoothIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _bluetoothServer.Stop();
        }
    }
}
