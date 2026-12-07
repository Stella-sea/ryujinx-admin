using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Apm.Ipc
{
    // [Service("apm")]
    partial class ApmManager : IApmManager
    {
        [CmifCommand(0)]
        // OpenSession() -> object<nn::apm::ISession>
        public ApmResult OpenSession(out IApmSession session)
        {
            session = new ApmSession();

            return ApmResult.Success;
        }

        [CmifCommand(1)]
        // GetPerformanceMode() -> nn::apm::PerformanceMode
        public ApmResult GetPerformanceMode(out PerformanceMode performanceMode)
        {
            performanceMode = Device.Current.PerformanceState.PerformanceMode;

            return ApmResult.Success;
        }

        [CmifCommand(6)] // 7.0.0+
        // IsCpuOverclockEnabled() -> bool
        public ApmResult IsCpuOverclockEnabled(out bool enabled)
        {
            enabled = Device.Current.PerformanceState.CpuOverclockEnabled;

            return ApmResult.Success;
        }
    }
}
