using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SixAxis
{
    [StructLayout(LayoutKind.Sequential, Size = 0x4)]
    public struct ConsoleSixAxisSensorHandle
    {
        public uint Value = 0x13;

        public ConsoleSixAxisSensorHandle()
        {
        }
    }
}
