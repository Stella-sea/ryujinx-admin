using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ptm.Apm.Ipc
{
    public partial class SystemManager : ISystemManager
    {
        [CmifCommand(0)]
        public ApmResult RequestPerformanceMode(PerformanceMode performanceMode)
        {
            Device.Current.PerformanceState.PerformanceMode = performanceMode;
            
            return ApmResult.Success;
        }

        [CmifCommand(6)]
        public ApmResult SetCpuBoostMode(CpuBoostMode cpuBoostMode)
        {
            Device.Current.PerformanceState.CpuBoostMode = cpuBoostMode;
            
            return ApmResult.Success;
        }

        [CmifCommand(7)]
        public ApmResult GetCurrentPerformanceConfiguration(out PerformanceConfiguration performanceConfiguration)
        {
            performanceConfiguration = Device.Current.PerformanceState.GetCurrentPerformanceConfiguration(Device.Current.PerformanceState.PerformanceMode);
            
            return ApmResult.Success;
        }
    }
}
