using System;

namespace Ryujinx.Horizon.Sdk.Socket.Types
{
    [Flags]
    enum BsdSocketCreationFlags
    {
        None = 0,
        CloseOnExecution = 1,
        NonBlocking = 2,

        FlagsShift = 28,
    }
}
