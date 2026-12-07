using Ryujinx.Horizon.Results;

namespace Ryujinx.Horizon.Sdk.Sf
{
    enum CmifResult
    {
        ModuleId = 10,
        ErrorCodeShift = 9,

#pragma warning disable IDE0055 // Disable formatting
        NotSupported           = (1   << ErrorCodeShift) | ModuleId,
        InvalidHeaderSize      = (202 << ErrorCodeShift) | ModuleId,
        InvalidInHeader        = (211 << ErrorCodeShift) | ModuleId,
        InvalidOutHeader       = (212 << ErrorCodeShift) | ModuleId,
        UnknownCommandId       = (221 << ErrorCodeShift) | ModuleId,
        InvalidInRawSize       = (231 << ErrorCodeShift) | ModuleId,
        InvalidOutRawSize      = (232 << ErrorCodeShift) | ModuleId,
        InvalidInObjectsCount  = (235 << ErrorCodeShift) | ModuleId,
        InvalidOutObjectsCount = (236 << ErrorCodeShift) | ModuleId,
        InvalidInObject        = (239 << ErrorCodeShift) | ModuleId,
        TargetNotFound         = (261 << ErrorCodeShift) | ModuleId,
        OutOfDomainEntries     = (301 << ErrorCodeShift) | ModuleId,
        InvalidatedByUser      = (802 << ErrorCodeShift) | ModuleId,
        RequestDeferredByUser  = (812 << ErrorCodeShift) | ModuleId,
#pragma warning restore IDE0055
    }
    
    static class SfResultExtensions 
    {
#pragma warning disable IDE0055 // Disable formatting
        public static bool RequestContextChanged(this CmifResult result) => ((Result)result).InRange(800, 899);
        public static bool Invalidated(this CmifResult result)           => ((Result)result).InRange(801, 809);
        public static bool RequestDeferred(this CmifResult result)       => ((Result)result).InRange(811, 819);
#pragma warning restore IDE0055
    }
}
