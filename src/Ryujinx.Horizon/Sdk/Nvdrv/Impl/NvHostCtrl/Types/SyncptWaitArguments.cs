using Ryujinx.Horizon.Sdk.Nvdrv.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostCtrl.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct SyncptWaitArguments
    {
        public NvFence Fence;
        public int Timeout;
    }
}
