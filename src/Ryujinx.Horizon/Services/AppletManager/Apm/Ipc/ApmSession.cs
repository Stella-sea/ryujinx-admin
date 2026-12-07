using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Apm.Ipc
{
    partial class ApmSession : IApmSession
    {
        [CmifCommand(0)]
        // SetPerformanceConfiguration(nn::apm::PerformanceMode, nn::apm::PerformanceConfiguration)
        public ApmResult SetPerformanceConfiguration(PerformanceMode performanceMode, PerformanceConfiguration performanceConfiguration)
        {
            if (performanceMode > PerformanceMode.Boost)
            {
                return ApmResult.InvalidParameters;
            }

            switch (performanceMode)
            {
                case PerformanceMode.Default:
                    Device.Current.PerformanceState.DefaultPerformanceConfiguration = performanceConfiguration;
                    break;
                case PerformanceMode.Boost:
                    Device.Current.PerformanceState.BoostPerformanceConfiguration = performanceConfiguration;
                    break;
                default:
                    Logger.Error?.Print(LogClass.ServiceApm, $"PerformanceMode isn't supported: {performanceMode}");
                    break;
            }

            return ApmResult.Success;
        }

        [CmifCommand(1)]
        // GetPerformanceConfiguration(nn::apm::PerformanceMode) -> nn::apm::PerformanceConfiguration
        public ApmResult GetPerformanceConfiguration(PerformanceMode performanceMode, out PerformanceConfiguration performanceConfiguration)
        {
            performanceConfiguration = default;
            
            if (performanceMode > PerformanceMode.Boost)
            {
                return ApmResult.InvalidParameters;
            }
            
            performanceConfiguration = Device.Current.PerformanceState.GetCurrentPerformanceConfiguration(performanceMode);

            return ApmResult.Success;
        }

        [CmifCommand(2)] // 8.0.0+
        // SetCpuOverclockEnabled(bool)
        public ApmResult SetCpuOverclockEnabled(bool enabled)
        {
            Device.Current.PerformanceState.CpuOverclockEnabled = enabled;

            // NOTE: This call seems to overclock the system, since we emulate it, it's fine to do nothing instead.

            return ApmResult.Success;
        }
    }

}
