using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvMap.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct NvMapCreate
    {
        public uint Size;
        public int Handle;
    }
}
