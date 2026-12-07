namespace Ryujinx.Horizon.Sdk.Sm
{
    enum SmResult
    {
        ModuleId = 21,
        ErrorCodeShift = 9,

#pragma warning disable IDE0055 // Disable formatting
        OutOfProcess          = (1 << ErrorCodeShift) | ModuleId,
        InvalidClient         = (2 << ErrorCodeShift) | ModuleId,
        OutOfSessions         = (3 << ErrorCodeShift) | ModuleId,
        AlreadyRegistered     = (4 << ErrorCodeShift) | ModuleId,
        OutOfServices         = (5 << ErrorCodeShift) | ModuleId,
        InvalidServiceName    = (6 << ErrorCodeShift) | ModuleId,
        NotRegistered         = (7 << ErrorCodeShift) | ModuleId,
        NotAllowed            = (8 << ErrorCodeShift) | ModuleId,
        TooLargeAccessControl = (9 << ErrorCodeShift) | ModuleId
#pragma warning restore IDE0055
    }
}
