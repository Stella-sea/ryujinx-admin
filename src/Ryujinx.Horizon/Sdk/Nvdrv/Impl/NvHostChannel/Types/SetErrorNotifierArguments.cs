using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct SetErrorNotifierArguments
    {
        public ulong Offset;
        public ulong Size;
        public uint Mem;
        public uint Reserved;
    }
}
