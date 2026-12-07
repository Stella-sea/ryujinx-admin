using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Services.NvnFlinger;
using System;
using System.Threading;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class SelfController : ISelfController
    {
        private readonly ulong _pid;

        private readonly KEvent _libraryAppletLaunchableEvent;
        private int _libraryAppletLaunchableEventHandle;

        private KEvent _accumulatedSuspendedTickChangedEvent;
        private int _accumulatedSuspendedTickChangedEventHandle;

        private readonly Lock _fatalSectionLock = new();
        private int _fatalSectionCount;

        // TODO: Set this when the game goes in suspension (go back to home menu ect), we currently don't support that so we can keep it set to 0.
        private readonly ulong _accumulatedSuspendedTickValue = 0;

        // TODO: Determine where those fields are used.
#pragma warning disable IDE0052 // Remove unread private member
        private uint _screenShotPermission = 0;
        private bool _operationModeChangedNotification = false;
        private bool _performanceModeChangedNotification = false;
        private bool _restartMessageEnabled = false;
        private bool _outOfFocusSuspendingEnabled = false;
        private bool _handlesRequestToDisplay = false;
#pragma warning restore IDE0052
        private bool _autoSleepDisabled = false;
#pragma warning disable IDE0052 // Remove unread private member
        private bool _albumImageTakenNotificationEnabled = false;
        private bool _recordVolumeMuted = false;

        private uint _screenShotImageOrientation = 0;
#pragma warning restore IDE0052
        private uint _idleTimeDetectionExtension = 0;

        public SelfController(ulong pid)
        {
            _libraryAppletLaunchableEvent = new KEvent();
            _pid = pid;
        }

        [CmifCommand(0)]
        // Exit()
        public AmResult Exit()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(1)]
        // LockExit()
        public AmResult LockExit()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(2)]
        // UnlockExit()
        public AmResult UnlockExit()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(3)] // 2.0.0+
        // EnterFatalSection()
        public AmResult EnterFatalSection()
        {
            lock (_fatalSectionLock)
            {
                _fatalSectionCount++;
            }

            return AmResult.Success;
        }

        [CmifCommand(4)] // 2.0.0+
        // LeaveFatalSection()
        public AmResult LeaveFatalSection()
        {
            AmResult result = AmResult.Success;

            lock (_fatalSectionLock)
            {
                if (_fatalSectionCount != 0)
                {
                    _fatalSectionCount--;
                }
                else
                {
                    result = AmResult.UnbalancedFatalSection;
                }
            }

            return result;
        }

        [CmifCommand(9)]
        // GetLibraryAppletLaunchableEvent() -> handle<copy>
        public AmResult GetLibraryAppletLaunchableEvent([CopyHandle] out int eventHandle)
        {
            _libraryAppletLaunchableEvent.ReadableEvent.Signal();

            if (_libraryAppletLaunchableEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_libraryAppletLaunchableEvent.ReadableEvent, out _libraryAppletLaunchableEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _libraryAppletLaunchableEventHandle;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(10)]
        // SetScreenShotPermission(u32)
        public AmResult SetScreenShotPermission(uint screenShotPermission)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { screenShotPermission });

            _screenShotPermission = screenShotPermission;

            return AmResult.Success;
        }

        [CmifCommand(11)]
        // SetOperationModeChangedNotification(b8)
        public AmResult SetOperationModeChangedNotification(bool operationModeChangedNotification)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { operationModeChangedNotification });

            _operationModeChangedNotification = operationModeChangedNotification;

            return AmResult.Success;
        }

        [CmifCommand(12)]
        // SetPerformanceModeChangedNotification(b8)
        public AmResult SetPerformanceModeChangedNotification(bool performanceModeChangedNotification)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { performanceModeChangedNotification });

            _performanceModeChangedNotification = performanceModeChangedNotification;

            return AmResult.Success;
        }

        [CmifCommand(13)]
        // SetFocusHandlingMode(b8, b8, b8)
        public AmResult SetFocusHandlingMode(bool unknownFlag0, bool unknownFlag1, bool unknownFlag2)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { unknownFlag0, unknownFlag1, unknownFlag2 });

            return AmResult.Success;
        }

        [CmifCommand(14)]
        // SetRestartMessageEnabled(b8)
        public AmResult SetRestartMessageEnabled(bool restartMessageEnabled)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { restartMessageEnabled });

            _restartMessageEnabled = restartMessageEnabled;

            return AmResult.Success;
        }

        [CmifCommand(16)] // 2.0.0+
        // SetOutOfFocusSuspendingEnabled(b8)
        public AmResult SetOutOfFocusSuspendingEnabled(bool outOfFocusSuspendingEnabled)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { outOfFocusSuspendingEnabled });

            _outOfFocusSuspendingEnabled = outOfFocusSuspendingEnabled;

            return AmResult.Success;
        }

        [CmifCommand(19)] // 3.0.0+
        // SetScreenShotImageOrientation(u32)
        public AmResult SetScreenShotImageOrientation(uint screenShotImageOrientation)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { screenShotImageOrientation });

            _screenShotImageOrientation = screenShotImageOrientation;

            return AmResult.Success;
        }

        [CmifCommand(40)]
        // CreateManagedDisplayLayer() -> u64
        public AmResult CreateManagedDisplayLayer(out ulong layerId)
        {
            NvnFlingerService.SurfaceFlinger.CreateLayer(out layerId, _pid);
            NvnFlingerService.SurfaceFlinger.SetRenderLayer(layerId);

            return AmResult.Success;
        }

        [CmifCommand(41)] // 4.0.0+
        // IsSystemBufferSharingEnabled()
        public AmResult IsSystemBufferSharingEnabled()
        {
            // NOTE: Service checks a private field and return an error if the SystemBufferSharing is disabled.

            return AmResult.NotImplemented;
        }

        [CmifCommand(44)] // 10.0.0+
        // CreateManagedDisplaySeparableLayer() -> (u64, u64)
        public AmResult CreateManagedDisplaySeparableLayer(out ulong displayLayerId, out ulong recordingLayerId)
        {
            NvnFlingerService.SurfaceFlinger.CreateLayer(out displayLayerId, _pid);
            NvnFlingerService.SurfaceFlinger.CreateLayer(out recordingLayerId, _pid);
            NvnFlingerService.SurfaceFlinger.SetRenderLayer(displayLayerId);

            return AmResult.Success;
        }

        [CmifCommand(50)]
        // SetHandlesRequestToDisplay(b8)
        public AmResult SetHandlesRequestToDisplay(bool handlesRequestToDisplay)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { handlesRequestToDisplay });

            _handlesRequestToDisplay = handlesRequestToDisplay;

            return AmResult.Success;
        }

        [CmifCommand(62)]
        // SetIdleTimeDetectionExtension(u32)
        public AmResult SetIdleTimeDetectionExtension(uint idleTimeDetectionExtension)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { idleTimeDetectionExtension });

            _idleTimeDetectionExtension = idleTimeDetectionExtension;

            return AmResult.Success;
        }

        [CmifCommand(63)]
        // GetIdleTimeDetectionExtension() -> u32
        public AmResult GetIdleTimeDetectionExtension(out uint idleTimeDetectionExtension)
        {
            idleTimeDetectionExtension = _idleTimeDetectionExtension;

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { _idleTimeDetectionExtension });

            return AmResult.Success;
        }

        [CmifCommand(65)]
        // ReportUserIsActive()
        public AmResult ReportUserIsActive()
        {
            // TODO: Call idle:sys ReportUserIsActive when implemented.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(67)] //3.0.0+
        // IsIlluminanceAvailable() -> bool
        public AmResult IsIlluminanceAvailable(out bool illuminanceAvailable)
        {
            // NOTE: This should call IsAmbientLightSensorAvailable through to Lbl, but there's no situation where we'd want false.
            illuminanceAvailable = true;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(68)]
        // SetAutoSleepDisabled(u8)
        public AmResult SetAutoSleepDisabled(bool autoSleepDisabled)
        {
            _autoSleepDisabled = autoSleepDisabled;

            return AmResult.Success;
        }

        [CmifCommand(69)]
        // IsAutoSleepDisabled() -> u8
        public AmResult IsAutoSleepDisabled(out bool autoSleepDisabled)
        {
            autoSleepDisabled = _autoSleepDisabled;

            return AmResult.Success;
        }

        [CmifCommand(71)] //5.0.0+
        // GetCurrentIlluminanceEx() -> (bool, f32)
        public AmResult GetCurrentIlluminanceEx(out bool overLimit, out float lux)
        {
            // TODO: The light value should be configurable - presumably users using software that takes advantage will want control.
            overLimit = true;
            lux = 10000f; // 10K lux is ambient light.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(80)] // 4.0.0+
        // SetWirelessPriorityMode(s32 wireless_priority_mode)
        public AmResult SetWirelessPriorityMode(WirelessPriorityMode wirelessPriorityMode)
        {
            if (wirelessPriorityMode > WirelessPriorityMode.Unknown2)
            {
                return AmResult.InvalidParameters;
            }

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { wirelessPriorityMode });

            return AmResult.Success;
        }

        [CmifCommand(90)] // 6.0.0+
        // GetAccumulatedSuspendedTickValue() -> u64
        public AmResult GetAccumulatedSuspendedTickValue(out ulong accumulatedSuspendedTickValue)
        {
            accumulatedSuspendedTickValue = _accumulatedSuspendedTickValue;

            return AmResult.Success;
        }

        [CmifCommand(91)] // 6.0.0+
        // GetAccumulatedSuspendedTickChangedEvent() -> handle<copy>
        public AmResult GetAccumulatedSuspendedTickChangedEvent([CopyHandle] out int eventHandle)
        {
            if (_accumulatedSuspendedTickChangedEventHandle == 0)
            {
                _accumulatedSuspendedTickChangedEvent = new KEvent();

                _accumulatedSuspendedTickChangedEvent.ReadableEvent.Signal();

                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_accumulatedSuspendedTickChangedEvent.ReadableEvent, out _accumulatedSuspendedTickChangedEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _accumulatedSuspendedTickChangedEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(100)] // 7.0.0+
        // SetAlbumImageTakenNotificationEnabled(u8)
        public AmResult SetAlbumImageTakenNotificationEnabled(bool albumImageTakenNotificationEnabled)
        {
            _albumImageTakenNotificationEnabled = albumImageTakenNotificationEnabled;

            return AmResult.Success;
        }

        [CmifCommand(120)] // 11.0.0+
        // SaveCurrentScreenshot(s32 album_report_option)
        public AmResult SaveCurrentScreenshot(AlbumReportOption albumReportOption)
        {
            if (albumReportOption > AlbumReportOption.Unknown3)
            {
                return AmResult.InvalidParameters;
            }

            Device.Current.UIHandler.TakeScreenshot();

            return AmResult.Success;
        }

        [CmifCommand(130)] // 13.0.0+
        // SetRecordVolumeMuted(b8)
        public AmResult SetRecordVolumeMuted(bool recordVolumeMuted)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { recordVolumeMuted });

            _recordVolumeMuted = recordVolumeMuted;

            return AmResult.Success;
        }
    }
}
