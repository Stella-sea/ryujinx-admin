using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Xcd.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x8, Pack = 0x4)]
    public struct DeviceHandle
    {
        public ulong Handle;

        public DeviceHandle(ulong handle)
        {
            Handle = handle;
        }

        public bool Equals(DeviceHandle other)
        {
            return Handle == other.Handle;
        }

        public override int GetHashCode()
        {
            return Handle.GetHashCode();
        }
    }
}
