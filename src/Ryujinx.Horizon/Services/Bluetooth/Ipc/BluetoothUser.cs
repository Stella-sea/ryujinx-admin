using Ryujinx.Horizon.Sdk.Bluetooth;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Bluetooth.Ipc
{
    partial class BluetoothUser : IBluetoothUser
    {
        [CmifCommand(9)]
        // RegisterBleEvent(pid) -> handle<copy>
        public BluetoothResult RegisterBleEvent([ClientProcessId] ulong pid, ulong pidPlaceholder, [CopyHandle] out int handle)
        {
            NxSettings.Settings.TryGetValue("bluetooth_debug!skip_boot", out object debugMode);

            if ((bool)debugMode!)
            {
                handle = BluetoothEventManager.RegisterBleDebugEventHandle;
            }
            else
            {
                handle = BluetoothEventManager.RegisterBleEventHandle;
            }

            return BluetoothResult.Success;
        }
    }
}
