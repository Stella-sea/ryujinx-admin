namespace Ryujinx.Horizon.Sdk.Socket.Resolver
{
    enum SfdnsresResult
    {
        ModuleId = 3,
        ErrorCodeShift = 9,

        Success = 0,

        ResultInternalError = (1023 << ErrorCodeShift) | ModuleId,
    }
}
