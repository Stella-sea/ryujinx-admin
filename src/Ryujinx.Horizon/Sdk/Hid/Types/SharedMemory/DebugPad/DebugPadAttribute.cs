using System;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugPad
{
    [Flags]
    public enum DebugPadAttribute : uint
    {
        None = 0,
        Connected = 1 << 0,
    }
}
