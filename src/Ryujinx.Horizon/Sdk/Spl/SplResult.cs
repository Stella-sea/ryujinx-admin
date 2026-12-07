namespace Ryujinx.Horizon.Sdk.Spl
{
    enum SplResult
    {
        ModuleId = 26,
        ErrorCodeShift = 9,

        Success = 0,

        NotImplemented = (1 << ErrorCodeShift) | ModuleId,
        InvalidArgument = (2 << ErrorCodeShift) | ModuleId,
        Busy = (3 << ErrorCodeShift) | ModuleId,
        NoAsyncOperation = (4 << ErrorCodeShift) | ModuleId,
        InvalidAsyncOperation = (5 << ErrorCodeShift) | ModuleId,
        NotPermitted = (6 << ErrorCodeShift) | ModuleId,
        NotInitialized = (7 << ErrorCodeShift) | ModuleId,
        InvalidArguments = (101 << ErrorCodeShift) | ModuleId
    }
}
