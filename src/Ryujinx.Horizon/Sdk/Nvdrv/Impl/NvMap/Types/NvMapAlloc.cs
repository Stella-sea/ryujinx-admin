using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvMap.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct NvMapAlloc
    {
        public int Handle;
        public int HeapMask;
        public int Flags;
        public int Align;
        public long Kind;
        public ulong Address;
    }
}
