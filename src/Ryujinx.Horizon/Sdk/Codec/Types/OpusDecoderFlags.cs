using System;

namespace Ryujinx.Horizon.Sdk.Codec.Types
{
    [Flags]
    enum OpusDecoderFlags : uint
    {
        None,
        LargeFrameSize = 1 << 0,
    }
}
