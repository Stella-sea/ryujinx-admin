namespace Ryujinx.Horizon.Sdk.Bluetooth
{
    enum BluetoothResult
    {
        ModuleId = 113,
        ErrorCodeShift = 9,

        Success = 0,

        DeviceAlreadyDisconnected = (3202 << ErrorCodeShift) | ModuleId,
        DeviceAlreadyConnected = (3205 << ErrorCodeShift) | ModuleId,
    }
}
