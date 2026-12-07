using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface ICommonStateGetter : IServiceObject
    {
        public AmResult GetEventHandle(out int eventHandle);
        public AmResult ReceiveMessage(out AppletMessage message);
        public AmResult GetOperationMode(out OperationMode mode);
        public AmResult GetPerformanceMode(out PerformanceMode performanceMode);
        public AmResult GetBootMode(out byte bootMode);
        public AmResult GetCurrentFocusState(out FocusState currentFocusState);
        public AmResult RequestToAcquireSleepLock();
        public AmResult GetAcquiredSleepLockEvent(out int eventHandle);
        public AmResult IsVrModeEnabled(out bool enabled);
        public AmResult SetVrModeEnabled(bool enabled);
        public AmResult SetLcdBacklighOffEnabled(bool enabled);
        public AmResult BeginVrModeEx();
        public AmResult EndVrModeEx();
        public AmResult GetDefaultDisplayResolution(out uint width, out uint height);
        public AmResult GetDefaultDisplayResolutionChangeEvent(out int eventHandle);
        public AmResult GetHdcpAuthenticationState(out uint state);
        public AmResult SetCpuBoostMode(CpuBoostMode cpuBoostMode);
        public AmResult GetCurrentPerformanceConfiguration(out PerformanceConfiguration performanceConfiguration);
        public AmResult GetSettingsPlatformRegion(out PlatformRegion platformRegion);
        public AmResult SetRequestExitToLibraryAppletAtExecuteNextProgramEnabled();
    }
}
