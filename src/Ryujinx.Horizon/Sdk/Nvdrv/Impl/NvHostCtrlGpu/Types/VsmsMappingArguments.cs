using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostCtrlGpu.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct VsmsMappingArguments
    {
        public byte Sm0GpcIndex;
        public byte Sm0TpcIndex;
        public byte Sm1GpcIndex;
        public byte Sm1TpcIndex;
        public uint Reserved;
    }
}
