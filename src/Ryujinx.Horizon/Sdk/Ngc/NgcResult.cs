namespace Ryujinx.Horizon.Sdk.Ngc
{
    enum NgcResult
    {
        ModuleId = 146,
        ErrorCodeShift = 9,

        InvalidPointer = (3 << ErrorCodeShift) | ModuleId,
        InvalidSize = (4 << ErrorCodeShift) | ModuleId,
        InvalidUtf8Encoding = (5 << ErrorCodeShift) | ModuleId,
        AllocationFailed = (101 << ErrorCodeShift) | ModuleId,
        DataAccessError = (102 << ErrorCodeShift) | ModuleId,
        GenericUtf8Error = (103 << ErrorCodeShift) | ModuleId
    }
}
