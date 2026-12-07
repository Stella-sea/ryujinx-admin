namespace Ryujinx.Horizon.Sdk.Mnpp
{
    enum MnppResult
    {
        ModuleId = 239,
        ErrorCodeShift = 9,

        Success = 0,

        InvalidArgument = (100 << ErrorCodeShift) | ModuleId,
        InvalidBufferSize = (101 << ErrorCodeShift) | ModuleId,
    }
}
