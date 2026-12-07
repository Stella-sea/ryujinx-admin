using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostAsGpu.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct BindChannelArguments
    {
        public int Fd;
    }
}
