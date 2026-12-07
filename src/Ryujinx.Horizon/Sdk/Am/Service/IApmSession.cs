using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IApmSession : IServiceObject
    {
        public ApmResult SetPerformanceConfiguration(
            PerformanceMode performanceMode,
            PerformanceConfiguration performanceConfiguration);

        public ApmResult GetPerformanceConfiguration(
            PerformanceMode performanceMode,
            out PerformanceConfiguration performanceConfiguration);

        public ApmResult SetCpuOverclockEnabled(bool enabled);
    }

}
