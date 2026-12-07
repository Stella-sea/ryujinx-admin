using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Codec.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x8, Pack = 0x4)]
    struct HardwareOpusDecoderParameterInternal
    {
        public int SampleRate;
        public int ChannelsCount;
    }
}
