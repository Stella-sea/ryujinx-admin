namespace Ryujinx.Horizon.Sdk.Codec
{
    enum CodecResult
    {
        ModuleId = 111,
        ErrorCodeShift = 9,

        InvalidLength = (3 << ErrorCodeShift) | ModuleId,
        OpusBadArg = (130 << ErrorCodeShift) | ModuleId,
        OpusInvalidPacket = (133 << ErrorCodeShift) | ModuleId,
        InvalidNumberOfStreams = (1000 << ErrorCodeShift) | ModuleId,
        InvalidSampleRate = (1001 << ErrorCodeShift) | ModuleId,
        InvalidChannelCount = (1002 << ErrorCodeShift) | ModuleId
    }
}
