using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct GetParameterArguments
    {
        public uint Parameter;
        public uint Value;
    }
}
