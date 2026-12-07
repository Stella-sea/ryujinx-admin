namespace Ryujinx.Horizon.Sdk.Arp
{
    public enum ArpResult
    {
        ModuleId = 157,
        ErrorCodeShift = 9,

        Success = 0,
        
        InvalidArgument = (30 << ErrorCodeShift) | ModuleId,
        InvalidPid = (31 << ErrorCodeShift) | ModuleId,
        InvalidPointer = (32 << ErrorCodeShift) | ModuleId,
        DataAlreadyBound = (42 << ErrorCodeShift) | ModuleId,
        AllocationFailed = (63 << ErrorCodeShift) | ModuleId,
        NoFreeInstance = (10 << ErrorCodeShift) | ModuleId,
        InvalidInstanceId = (10 << ErrorCodeShift) | ModuleId
    }
}
