namespace Ryujinx.Horizon.Results
{
    public enum OsResult
    {
        OsModuleId = 3,
        ErrorCodeShift = 9,

        Success = 0,

        NotAllocated = (1023 << ErrorCodeShift) | OsModuleId,
    }
}
