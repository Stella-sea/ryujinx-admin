using System;

namespace Ryujinx.Horizon.Sdk.Socket.Types
{
    [Flags]
    enum EventFdFlags : uint
    {
        None = 0,
        Semaphore = 1 << 0,
        NonBlocking = 1 << 2,
    }
}
