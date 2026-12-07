using System;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugMouse
{
    [Flags]
    public enum DebugMouseAttribute : uint
    {
        None = 0,
        Transferable = 1 << 0,
        IsConnected = 1 << 1,
    }
}
