using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hid.Types.Vibration
{
    [StructLayout(LayoutKind.Sequential, Size = 0x4)]
    public struct VibrationDeviceHandle
    {
        public byte NpadStyleIndex;
        public byte PlayerNumber;
        public byte DeviceIndex;
        public byte Reserved;
    }
}
