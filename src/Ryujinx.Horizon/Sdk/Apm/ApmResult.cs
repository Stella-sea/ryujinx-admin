namespace Ryujinx.Horizon.Sdk.Apm
{
    public enum ApmResult
    {
        ModuleId = 148,
        ErrorCodeShift = 9,

        Success = 0,

        InvalidParameters = (1 << ErrorCodeShift) | ModuleId,
    }
}
