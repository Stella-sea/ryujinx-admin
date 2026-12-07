using System;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostAsGpu.Types
{
    [Flags]
    enum AddressSpaceFlags : uint
    {
        FixedOffset = 1,
        RemapSubRange = 0x100,
    }
}
