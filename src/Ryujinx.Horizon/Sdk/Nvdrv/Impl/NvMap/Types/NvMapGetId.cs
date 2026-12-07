using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvMap.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct NvMapGetId
    {
        public int Id;
        public int Handle;
    }
}
