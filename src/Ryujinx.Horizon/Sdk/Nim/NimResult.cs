namespace Ryujinx.Horizon.Sdk.Nim
{
    enum NimResult
    {
        ModuleId = 137,
        ErrorCodeShift = 9,

        Success = 0,

        NullArgument = (90 << ErrorCodeShift) | ModuleId,
    }
}
