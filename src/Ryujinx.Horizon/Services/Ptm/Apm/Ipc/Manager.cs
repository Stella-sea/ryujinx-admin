using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ptm.Apm.Ipc
{
    public partial class Manager : IManager
    {
        [CmifCommand(0)]
        public ApmResult OpenSession(out ISession session)
        {
            session = new Session();

            return ApmResult.Success;
        }

        [CmifCommand(1)]
        public ApmResult GetPerformanceMode(out PerformanceMode performanceMode)
        {
            performanceMode = Device.Current.PerformanceState.PerformanceMode;
            
            return ApmResult.Success;
        }

        [CmifCommand(6)]
        public ApmResult IsCpuOverclockEnabled(out bool isCpuOverclockEnabled)
        {
            isCpuOverclockEnabled = Device.Current.PerformanceState.CpuOverclockEnabled;
            
            return ApmResult.Success;
        }
    }
}
