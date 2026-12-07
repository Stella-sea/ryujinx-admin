using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SixAxis
{
    [StructLayout(LayoutKind.Sequential, Size = 0x4)]
    public struct SixAxisSensorHandle
    {
        public byte NpadStyleIndex;
        public byte PlayerNumber;
        public byte DeviceIndex;
        public byte Reserved;
    }
}
