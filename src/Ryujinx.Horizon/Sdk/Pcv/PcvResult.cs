namespace Ryujinx.Horizon.Sdk.Pcv
{
    public enum PcvResult
    {
        ModuleId = 30,
        ErrorCodeShift = 9,

        Success = 0,

        InvalidArgument = (5 << ErrorCodeShift) | ModuleId,
    }
}
