using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostCtrlGpu.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct ZbcSetTableArguments
    {
        public Array4<uint> ColorDs;
        public Array4<uint> ColorL2;
        public uint Depth;
        public uint Format;
        public uint Type;
    }
}
