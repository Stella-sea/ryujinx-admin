using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Apm
{
    interface ISystemManager : IServiceObject
    {
        ApmResult RequestPerformanceMode(PerformanceMode performanceMode);
        ApmResult SetCpuBoostMode(CpuBoostMode cpuBoostMode);
        ApmResult GetCurrentPerformanceConfiguration(out PerformanceConfiguration performanceConfiguration);
    }
}
