using System;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Npad
{
    [Flags]
    public enum NpadSystemButtonProperties : uint
    {
        None = 0,
        IsUnintendedHomeButtonInputProtectionEnabled = 1 << 0,
    }
}
