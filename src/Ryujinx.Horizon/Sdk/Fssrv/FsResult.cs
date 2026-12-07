namespace Ryujinx.Horizon.Sdk.Fssrv
{
    public enum FsResult
    {
        ModuleId = 2,
        ErrorCodeShift = 9,
        
        Success = 0,

        PathNotFound = (1 << ErrorCodeShift) | ModuleId,
        PathAlreadyExists = (2 << ErrorCodeShift) | ModuleId,
        PathAlreadyInUse = (7 << ErrorCodeShift) | ModuleId,
        PartitionNotFound = (1001 << ErrorCodeShift) | ModuleId,
        TargetNotFound = (1002 << ErrorCodeShift) | ModuleId,
        InvalidInput = (6001 << ErrorCodeShift) | ModuleId,
    }
}
