using System;

namespace Ryujinx.Horizon.Sdk.Lm.Types
{
    [Flags]
    enum LogPacketFlags : byte
    {
        IsHead = 1 << 0,
        IsTail = 1 << 1,
        IsLittleEndian = 1 << 2,
    }
}
