using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ptm.Apm.Ipc
{
    partial class Session : ISession
    {
        [CmifCommand(0)]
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
        public ApmResult GetPerformanceConfiguration(PerformanceMode performanceMode, out PerformanceConfiguration performanceConfiguration)
        {
            if (performanceMode > PerformanceMode.Boost)
            {
                performanceConfiguration = 0;

                return ApmResult.InvalidParameters;
            }

            performanceConfiguration = Device.Current.PerformanceState.GetCurrentPerformanceConfiguration(performanceMode);

            return ApmResult.Success;
        }

        [CmifCommand(2)]
        public ApmResult SetCpuOverclockEnabled(bool enabled)
        {
            // NOTE: This call seems to overclock the system, since we emulate it, it's fine to do nothing instead.
            Device.Current.PerformanceState.CpuOverclockEnabled = enabled;

            return ApmResult.Success;
        }
    }
}
