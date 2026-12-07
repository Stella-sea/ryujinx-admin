using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostAsGpu.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct VaRegion
    {
        public ulong Offset;
        public uint PageSize;
        public uint Padding;
        public ulong Pages;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct GetVaRegionsArguments
    {
        public ulong Unused;
        public uint BufferSize;
        public uint Padding;
        public Array2<VaRegion> Regions;
    }
}
