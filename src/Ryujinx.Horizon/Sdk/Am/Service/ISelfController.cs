using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface ISelfController : IServiceObject
    {
        public AmResult Exit();
        public AmResult LockExit();
        public AmResult UnlockExit();
        public AmResult EnterFatalSection();
        public AmResult LeaveFatalSection();
        public AmResult GetLibraryAppletLaunchableEvent(out int eventHandle);
        public AmResult SetScreenShotPermission(uint screenShotPermission);
        public AmResult SetOperationModeChangedNotification(bool operationModeChangedNotification);
        public AmResult SetPerformanceModeChangedNotification(bool performanceModeChangedNotification);
        public AmResult SetFocusHandlingMode(bool unknownFlag0, bool unknownFlag1, bool unknownFlag2);
        public AmResult SetRestartMessageEnabled(bool restartMessageEnabled);
        public AmResult SetOutOfFocusSuspendingEnabled(bool outOfFocusSuspendingEnabled);
        public AmResult SetScreenShotImageOrientation(uint screenShotImageOrientation);
        public AmResult CreateManagedDisplayLayer(out ulong layerId);
        public AmResult IsSystemBufferSharingEnabled();
        public AmResult CreateManagedDisplaySeparableLayer(out ulong displayLayerId, out ulong recordingLayerId);
        public AmResult SetHandlesRequestToDisplay(bool handlesRequestToDisplay);
        public AmResult SetIdleTimeDetectionExtension(uint idleTimeDetectionExtension);
        public AmResult GetIdleTimeDetectionExtension(out uint idleTimeDetectionExtension);
        public AmResult ReportUserIsActive();
        public AmResult IsIlluminanceAvailable(out bool illuminanceAvailable);
        public AmResult SetAutoSleepDisabled(bool autoSleepDisabled);
        public AmResult IsAutoSleepDisabled(out bool autoSleepDisabled);
        public AmResult GetCurrentIlluminanceEx(out bool overLimit, out float lux);
        public AmResult SetWirelessPriorityMode(WirelessPriorityMode wirelessPriorityMode);
        public AmResult GetAccumulatedSuspendedTickValue(out ulong accumulatedSuspendedTickValue);
        public AmResult GetAccumulatedSuspendedTickChangedEvent(out int eventHandle);
        public AmResult SetAlbumImageTakenNotificationEnabled(bool albumImageTakenNotificationEnabled);
        public AmResult SaveCurrentScreenshot(AlbumReportOption albumReportOption);
        public AmResult SetRecordVolumeMuted(bool recordVolumeMuted);
    }
}
