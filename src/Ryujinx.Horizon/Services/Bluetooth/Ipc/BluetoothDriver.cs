using Ryujinx.Horizon.Sdk.Bluetooth;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Bluetooth.Ipc
{
    partial class BluetoothDriver : IBluetoothDriver, IDisposable
    {
#pragma warning disable CS0414, IDE0052 // Remove unread private member
        private string _unknownLowEnergy;
#pragma warning restore CS0414, IDE0052
        
        

        [CmifCommand(46)]
        // InitializeBluetoothLe() -> handle<copy>
        public BluetoothResult InitializeBle([CopyHandle] out int handle)
        {
            NxSettings.Settings.TryGetValue("bluetooth_debug!skip_boot", out object debugMode);

            if ((bool)debugMode!)
            {
                BluetoothEventManager.InitDebug();

                handle = BluetoothEventManager.InitializeBleDebugEventHandle;
            }
            else
            {
                _unknownLowEnergy = "low_energy";

                BluetoothEventManager.Init();

                handle = BluetoothEventManager.InitializeBleEventHandle;
            }
            
            return BluetoothResult.Success;
        }

        public void Dispose()
        {
            BluetoothEventManager.Dispose();
        }
    }
}
