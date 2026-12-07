using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostAsGpu.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct FreeSpaceArguments
    {
        public ulong Offset;
        public uint Pages;
        public uint PageSize;
    }
}
