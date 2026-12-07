using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Bluetooth
{
    interface IBluetoothDriver : IServiceObject
    {
        public BluetoothResult InitializeBle(out int handle);
    }
}
