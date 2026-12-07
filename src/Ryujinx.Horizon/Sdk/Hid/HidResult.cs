namespace Ryujinx.Horizon.Sdk.Hid
{
    public enum HidResult
    {
        ModuleId = 202,
        ErrorCodeShift = 9,

        Success = 0,

        InvalidNpadDeviceType = (122 << ErrorCodeShift) | ModuleId,
        InvalidNpadIdType = (123 << ErrorCodeShift) | ModuleId,
        InvalidDeviceIndex = (124 << ErrorCodeShift) | ModuleId,
        InvalidBufferSize = (131 << ErrorCodeShift) | ModuleId,
    }
}
