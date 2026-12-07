using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct AllocObjCtxArguments
    {
        public uint ClassNumber;
        public uint Flags;
        public ulong ObjectId;
    }
}
