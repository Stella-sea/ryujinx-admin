using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct ZcullBindArguments
    {
        public ulong GpuVirtualAddress;
        public uint Mode;
        public uint Reserved;
    }
}
