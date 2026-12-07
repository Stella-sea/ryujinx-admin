using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvMap.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct NvMapFree
    {
        public int Handle;
        public int Padding;
        public ulong Address;
        public uint Size;
        public int Flags;
    }
}
