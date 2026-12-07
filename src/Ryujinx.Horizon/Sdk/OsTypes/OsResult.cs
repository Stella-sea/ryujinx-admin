namespace Ryujinx.Horizon.Sdk.OsTypes
{
    enum OsResult
    {
        ModuleId = 3,
        ErrorCodeShift = 9,

        OutOfResource = (9 << ErrorCodeShift) | ModuleId
    }
}
