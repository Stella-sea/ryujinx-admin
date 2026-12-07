namespace Ryujinx.Horizon.Sdk.Audio
{
    enum AudioResult
    {
        ModuleId = 153,
        ErrorCodeShift = 9,

        DeviceNotFound = (1 << ErrorCodeShift) | ModuleId,
        UnsupportedRevision = (2 << ErrorCodeShift) | ModuleId,
        NotImplemented = (513 << ErrorCodeShift) | ModuleId
    }
}
