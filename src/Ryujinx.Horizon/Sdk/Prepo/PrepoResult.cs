namespace Ryujinx.Horizon.Sdk.Prepo
{
    public enum PrepoResult
    {
        ModuleId = 129,
        ErrorCodeShift = 9,

        Success = 0,
        
        InvalidArgument = (1 << ErrorCodeShift) | ModuleId,
        InvalidState = (5 << ErrorCodeShift) | ModuleId,
        InvalidBufferSize = (9 << ErrorCodeShift) | ModuleId,
        PermissionDenied = (90 << ErrorCodeShift) | ModuleId,
        InvalidPid = (101 << ErrorCodeShift) | ModuleId,
    }
}
