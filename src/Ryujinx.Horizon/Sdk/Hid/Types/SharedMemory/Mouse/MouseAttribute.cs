using System;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Mouse
{
    [Flags]
    public enum MouseAttribute : uint
    {
        None = 0,
        Transferable = 1 << 0,
        IsConnected = 1 << 1,
    }
}
