namespace Ryujinx.Horizon.Sdk.Sf.Hipc
{
    enum HipcResult
    {
        ModuleId = 11,
        ErrorCodeShift = 9,

#pragma warning disable IDE0055 // Disable formatting
        OutOfSessionMemory    = (102 << ErrorCodeShift) | ModuleId,
        OutOfSessions         = (131 << ErrorCodeShift) | ModuleId,
        PointerBufferTooSmall = (141 << ErrorCodeShift) | ModuleId,
        OutOfDomains          = (200 << ErrorCodeShift) | ModuleId,
        InvalidRequestSize    = (402 << ErrorCodeShift) | ModuleId,
        UnknownCommandType    = (403 << ErrorCodeShift) | ModuleId,
        InvalidCmifRequest    = (420 << ErrorCodeShift) | ModuleId,
        TargetNotDomain       = (491 << ErrorCodeShift) | ModuleId,
        DomainObjectNotFound  = (492 << ErrorCodeShift) | ModuleId
        #pragma warning restore IDE0055
    }
}
