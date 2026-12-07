using Ryujinx.Horizon.Sdk.Nvdrv.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct SubmitGpfifoArguments
    {
        public long Address;
        public int NumEntries;
        public SubmitGpfifoFlags Flags;
        public NvFence Fence;
    }
}
