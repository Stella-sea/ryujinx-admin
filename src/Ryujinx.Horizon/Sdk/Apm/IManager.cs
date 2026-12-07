using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Apm
{
    interface IManager : IServiceObject
    {
        ApmResult OpenSession(out ISession session);
        ApmResult GetPerformanceMode(out PerformanceMode performanceMode);
        ApmResult IsCpuOverclockEnabled(out bool isCpuOverclockEnabled);
    }
}
