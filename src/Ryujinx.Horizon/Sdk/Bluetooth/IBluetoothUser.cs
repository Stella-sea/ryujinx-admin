using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Bluetooth
{
    interface IBluetoothUser : IServiceObject
    {
        public BluetoothResult RegisterBleEvent(ulong pid, ulong pidPlaceholder, out int handle);
    }
}
