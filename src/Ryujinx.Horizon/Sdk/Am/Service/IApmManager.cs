using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IApmManager : IServiceObject
    {
        public ApmResult OpenSession(out IApmSession session);
        public ApmResult GetPerformanceMode(out PerformanceMode performanceMode);
        public ApmResult IsCpuOverclockEnabled(out bool enabled);
    }
}
