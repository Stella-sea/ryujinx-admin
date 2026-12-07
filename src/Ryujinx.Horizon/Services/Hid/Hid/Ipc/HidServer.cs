using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Hid.Types;
using Ryujinx.Horizon.Sdk.Hid.Types.HidDevices;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Npad;
using Ryujinx.Horizon.Sdk.Hid.Types.SixAxis;
using Ryujinx.Horizon.Sdk.Hid.Types.TouchScreen;
using Ryujinx.Horizon.Sdk.Hid.Types.Vibration;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using System;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Services.Hid.Hid.Ipc
{
    partial class HidServer : IHidServer, IDisposable
    {
        private SystemEventType _xpadIdEvent;
        private SystemEventType _palmaOperationCompleteEvent;

        private bool _sixAxisSensorFusionEnabled;
        private bool _unintendedHomeButtonInputProtectionEnabled;
        private bool _npadAnalogStickCenterClampEnabled;
        private bool _vibrationPermitted;
        private bool _usbFullKeyControllerEnabled;
        private readonly bool _isFirmwareUpdateAvailableForSixAxisSensor;
        private bool _isSixAxisSensorUnalteredPassthroughEnabled;

        private NpadHandheldActivationMode _npadHandheldActivationMode;
        private GyroscopeZeroDriftMode _gyroscopeZeroDriftMode;

        private NpadCommunicationMode _npadCommunicationMode;
        private AccelerometerPlayMode _accelerometerPlayMode;
#pragma warning disable CS0649 // Field is never assigned to
        private readonly VibrationGcErmCommand _vibrationGcErmCommand;
#pragma warning restore CS0649
        private float _sevenSixAxisSensorFusionStrength;

        private SensorFusionParameters _sensorFusionParams;
        private AccelerometerParameters _accelerometerParams;

        public HidServer()
        {
            Os.CreateSystemEvent(out _xpadIdEvent, EventClearMode.ManualClear, interProcess: true);
            Os.CreateSystemEvent(out _palmaOperationCompleteEvent, EventClearMode.ManualClear, interProcess: true);

            _npadHandheldActivationMode = NpadHandheldActivationMode.Dual;
            _gyroscopeZeroDriftMode = GyroscopeZeroDriftMode.Standard;

            _isFirmwareUpdateAvailableForSixAxisSensor = false;

            _sensorFusionParams = new SensorFusionParameters();
            _accelerometerParams = new AccelerometerParameters();

            // TODO: signal event at right place
            Os.SignalSystemEvent(ref _xpadIdEvent);

            _vibrationPermitted = true;
        }

        [CmifCommand(0)]
        // CreateAppletResource(nn::applet::AppletResourceUserId) -> object<nn::hid::IAppletResource>
        public HidResult CreateAppletResource(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            out IAppletResource appletResource)
        {
            appletResource = new AppletResource(HidService.HidImpl.HidSharedMem);

            return HidResult.Success;
        }

        [CmifCommand(1)]
        // ActivateDebugPad(nn::applet::AppletResourceUserId)
        public HidResult ActivateDebugPad(
            [ClientProcessId] ulong pid, 
            AppletResourceUserId appletResourceUserId)
        {
            // Initialize entries to avoid issues with some games.

            for (int entry = 0; entry < HidImpl.SharedMemEntryCount; entry++)
            {
                HidService.HidImpl.DebugPad.Update();
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(11)]
        // ActivateTouchScreen(nn::applet::AppletResourceUserId)
        public HidResult ActivateTouchScreen(
            [ClientProcessId] ulong pid, 
            AppletResourceUserId appletResourceUserId)
        {
            HidService.HidImpl.Touchscreen.Active = true;

            // Initialize entries to avoid issues with some games.

            for (int entry = 0; entry < HidImpl.SharedMemEntryCount; entry++)
            {
                HidService.HidImpl.Touchscreen.Update();
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(21)]
        // ActivateMouse(nn::applet::AppletResourceUserId)
        public HidResult ActivateMouse(
            [ClientProcessId] ulong pid, 
            AppletResourceUserId appletResourceUserId)
        {
            HidService.HidImpl.Mouse.Active = true;

            // Initialize entries to avoid issues with some games.

            for (int entry = 0; entry < HidImpl.SharedMemEntryCount; entry++)
            {
                HidService.HidImpl.Mouse.Update(0, 0);
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(26)]
        // ActivateDebugMouse(nn::applet::AppletResourceUserId)
        public HidResult ActivateDebugMouse(
            [ClientProcessId] ulong pid, 
            AppletResourceUserId appletResourceUserId)
        {
            HidService.HidImpl.DebugMouse.Active = true;

            // Initialize entries to avoid issues with some games.

            for (int entry = 0; entry < HidImpl.SharedMemEntryCount; entry++)
            {
                HidService.HidImpl.DebugMouse.Update();
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(31)]
        // ActivateKeyboard(nn::applet::AppletResourceUserId)
        public HidResult ActivateKeyboard(
            [ClientProcessId] ulong pid, 
            AppletResourceUserId appletResourceUserId)
        {
            HidService.HidImpl.Keyboard.Active = true;

            // Initialize entries to avoid issues with some games.

            KeyboardInput emptyInput = new()
            {
                Keys = new ulong[4],
            };

            for (int entry = 0; entry < HidImpl.SharedMemEntryCount; entry++)
            {
                HidService.HidImpl.Keyboard.Update(emptyInput);
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(32)]
        // SendKeyboardLockKeyEvent(uint flags, pid)
        public HidResult SendKeyboardLockKeyEvent(
            [ClientProcessId] ulong pid, 
            KeyboardLockKeyEvent flags, 
            AppletResourceUserId appletResourceUserId)
        {
            // NOTE: This signal the keyboard driver about lock events.

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { flags });

            return HidResult.Success;
        }

        [CmifCommand(40)]
        // AcquireXpadIdEventHandle(ulong XpadId) -> nn::sf::NativeHandle
        public HidResult AcquireXpadIdEventHandle(ulong xpadId, [CopyHandle] out int eventHandle)
        {
            eventHandle = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { xpadId });

            return HidResult.Success;
        }

        [CmifCommand(41)]
        // ReleaseXpadIdEventHandle(ulong XpadId)
        public HidResult ReleaseXpadIdEventHandle(ulong xpadId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { xpadId });

            return HidResult.Success;
        }

        [CmifCommand(51)]
        // ActivateXpad(nn::hid::BasicXpadId, nn::applet::AppletResourceUserId)
        public HidResult ActivateXpad(
            [ClientProcessId] ulong pid,
            uint basicXpadId, 
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, basicXpadId });

            return HidResult.Success;
        }

        [CmifCommand(55)]
        // GetXpadIds() -> long IdsCount, buffer<array<nn::hid::BasicXpadId>, type: 0xa>
        public HidResult GetXpadIds(
            out long count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<uint> ids)
        {
            ids[0] = 0;
            ids[1] = 1;
            ids[2] = 2;
            ids[3] = 3;
            count = 4;

            Logger.Stub?.PrintStub(LogClass.ServiceHid);

            return HidResult.Success;
        }

        [CmifCommand(56)]
        // ActivateJoyXpad(nn::hid::JoyXpadId)
        public HidResult ActivateJoyXpad(uint joyXpadId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { joyXpadId });

            return HidResult.Success;
        }

        [CmifCommand(58)]
        // GetJoyXpadLifoHandle(nn::hid::JoyXpadId) -> nn::sf::NativeHandle
        public HidResult GetJoyXpadLifoHandle(uint joyXpadId, [CopyHandle] out int lifoHandle)
        {
            lifoHandle = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { joyXpadId });

            return HidResult.Success;
        }

        [CmifCommand(59)]
        // GetJoyXpadIds() -> long IdsCount, buffer<array<nn::hid::JoyXpadId>, type: 0xa>
        public HidResult GetJoyXpadIds(
            out long count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<uint> ids)
        {
            count = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid);

            return HidResult.Success;
        }

        [CmifCommand(60)]
        // ActivateSixAxisSensor(nn::hid::BasicXpadId)
        public HidResult ActivateSixAxisSensor(uint basicXpadId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { basicXpadId });

            return HidResult.Success;
        }

        [CmifCommand(61)]
        // DeactivateSixAxisSensor(nn::hid::BasicXpadId)
        public HidResult DeactivateSixAxisSensor(uint basicXpadId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { basicXpadId });

            return HidResult.Success;
        }

        [CmifCommand(62)]
        // GetSixAxisSensorLifoHandle(nn::hid::BasicXpadId) -> nn::sf::NativeHandle
        public HidResult GetSixAxisSensorLifoHandle(uint basicXpadId, [CopyHandle] out int lifoHandle)
        {
            lifoHandle = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { basicXpadId });

            return HidResult.Success;
        }

        [CmifCommand(63)]
        // ActivateJoySixAxisSensor(nn::hid::JoyXpadId)
        public HidResult ActivateJoySixAxisSensor(uint joyXpadId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { joyXpadId });

            return HidResult.Success;
        }

        [CmifCommand(64)]
        // DeactivateJoySixAxisSensor(nn::hid::JoyXpadId)
        public HidResult DeactivateJoySixAxisSensor(uint joyXpadId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { joyXpadId });

            return HidResult.Success;
        }

        [CmifCommand(65)]
        // GetJoySixAxisSensorLifoHandle(nn::hid::JoyXpadId) -> nn::sf::NativeHandle
        public HidResult GetJoySixAxisSensorLifoHandle(uint joyXpadId, [CopyHandle] out int lifoHandle)
        {
            lifoHandle = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { joyXpadId });

            return HidResult.Success;
        }

        [CmifCommand(66)]
        // StartSixAxisSensor(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult StartSixAxisSensor(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(67)]
        // StopSixAxisSensor(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult StopSixAxisSensor(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(68)]
        // IsSixAxisSensorFusionEnabled(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId) -> bool IsEnabled
        public HidResult IsSixAxisSensorFusionEnabled(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool isEnabled)
        {
            isEnabled = _sixAxisSensorFusionEnabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _sixAxisSensorFusionEnabled });

            return HidResult.Success;
        }

        [CmifCommand(69)]
        // EnableSixAxisSensorFusion(bool Enabled, nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult EnableSixAxisSensorFusion(
            [ClientProcessId] ulong pid,
            bool enabled,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            _sixAxisSensorFusionEnabled = enabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _sixAxisSensorFusionEnabled });

            return HidResult.Success;
        }

        [CmifCommand(70)]
        // SetSixAxisSensorFusionParameters(nn::hid::SixAxisSensorHandle, float RevisePower, float ReviseRange, nn::applet::AppletResourceUserId)
        public HidResult SetSixAxisSensorFusionParameters(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            float revisePower,
            float reviseRange,
            AppletResourceUserId appletResourceUserId)
        {
            _sensorFusionParams = new SensorFusionParameters
            {
                RevisePower = revisePower,
                ReviseRange = reviseRange,
            };

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _sensorFusionParams.RevisePower, _sensorFusionParams.ReviseRange });

            return HidResult.Success;
        }

        [CmifCommand(71)]
        // GetSixAxisSensorFusionParameters(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId) -> float RevisePower, float ReviseRange)
        public HidResult GetSixAxisSensorFusionParameters(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out float revisePower,
            out float reviseRange)
        {
            revisePower = _sensorFusionParams.RevisePower;
            reviseRange = _sensorFusionParams.ReviseRange;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _sensorFusionParams.RevisePower, _sensorFusionParams.ReviseRange });

            return HidResult.Success;
        }

        [CmifCommand(72)]
        // ResetSixAxisSensorFusionParameters(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult ResetSixAxisSensorFusionParameters(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            _sensorFusionParams.RevisePower = 0;
            _sensorFusionParams.ReviseRange = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _sensorFusionParams.RevisePower, _sensorFusionParams.ReviseRange });

            return HidResult.Success;
        }

        [CmifCommand(73)]
        // SetAccelerometerParameters(nn::hid::SixAxisSensorHandle, float X, float Y, nn::applet::AppletResourceUserId)
        public HidResult SetAccelerometerParameters(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            float x,
            float y,
            AppletResourceUserId appletResourceUserId)
        {
            _accelerometerParams = new AccelerometerParameters
            {
                X = x,
                Y = y,
            };

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _accelerometerParams.X, _accelerometerParams.Y });

            return HidResult.Success;
        }

        [CmifCommand(74)]
        // GetAccelerometerParameters(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId) -> float X, float Y
        public HidResult GetAccelerometerParameters(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out float x,
            out float y)
        {
            x = _accelerometerParams.X;
            y = _accelerometerParams.Y;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _accelerometerParams.X, _accelerometerParams.Y });

            return HidResult.Success;
        }

        [CmifCommand(75)]
        // ResetAccelerometerParameters(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult ResetAccelerometerParameters(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            _accelerometerParams.X = 0;
            _accelerometerParams.Y = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _accelerometerParams.X, _accelerometerParams.Y });

            return HidResult.Success;
        }

        [CmifCommand(76)]
        // SetAccelerometerPlayMode(nn::hid::SixAxisSensorHandle, uint PlayMode, nn::applet::AppletResourceUserId)
        public HidResult SetAccelerometerPlayMode(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AccelerometerPlayMode accelerometerPlayMode,
            AppletResourceUserId appletResourceUserId)
        {
            _accelerometerPlayMode = accelerometerPlayMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _accelerometerPlayMode });

            return HidResult.Success;
        }

        [CmifCommand(77)]
        // GetAccelerometerPlayMode(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId) -> uint PlayMode
        public HidResult GetAccelerometerPlayMode(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out AccelerometerPlayMode accelerometerPlayMode)
        {
            accelerometerPlayMode = _accelerometerPlayMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _accelerometerPlayMode });

            return HidResult.Success;
        }

        [CmifCommand(78)]
        // ResetAccelerometerPlayMode(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult ResetAccelerometerPlayMode(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            _accelerometerPlayMode = AccelerometerPlayMode.Loose;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _accelerometerPlayMode });

            return HidResult.Success;
        }

        [CmifCommand(79)]
        // SetGyroscopeZeroDriftMode(nn::hid::SixAxisSensorHandle, uint GyroscopeZeroDriftMode, nn::applet::AppletResourceUserId)
        public HidResult SetGyroscopeZeroDriftMode(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            GyroscopeZeroDriftMode gyroscopeZeroDriftMode,
            AppletResourceUserId appletResourceUserId)
        {
            _gyroscopeZeroDriftMode = gyroscopeZeroDriftMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _gyroscopeZeroDriftMode });

            return HidResult.Success;
        }

        [CmifCommand(80)]
        // GetGyroscopeZeroDriftMode(nn::applet::AppletResourceUserId, nn::hid::SixAxisSensorHandle) -> int GyroscopeZeroDriftMode
        public HidResult GetGyroscopeZeroDriftMode(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out GyroscopeZeroDriftMode gyroscopeZeroDriftMode)
        {
            gyroscopeZeroDriftMode = _gyroscopeZeroDriftMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _gyroscopeZeroDriftMode });

            return HidResult.Success;
        }

        [CmifCommand(81)]
        // ResetGyroscopeZeroDriftMode(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult ResetGyroscopeZeroDriftMode(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            _gyroscopeZeroDriftMode = GyroscopeZeroDriftMode.Standard;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _gyroscopeZeroDriftMode });

            return HidResult.Success;
        }

        [CmifCommand(82)]
        // IsSixAxisSensorAtRest(nn::hid::SixAxisSensorHandle, nn::applet::AppletResourceUserId) -> bool IsAtRest
        public HidResult IsSixAxisSensorAtRest(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool isAtRest)
        {
            int playerNumber = sixAxisSensorHandle.PlayerNumber;
            
            // TODO: link to HidService.Hid.Npads.SixAxisActive when properly implemented
            // We currently do not support stopping or starting SixAxisTracking.
            
            isAtRest = HidService.HidImpl.Npads.isAtRest(playerNumber);
            return HidResult.Success;
        }

        [CmifCommand(83)] // 6.0.0+
        // IsFirmwareUpdateAvailableForSixAxisSensor(nn::hid::AppletResourceUserId, nn::hid::SixAxisSensorHandle, pid) -> bool UpdateAvailable
        public HidResult IsFirmwareUpdateAvailableForSixAxisSensor(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool updateAvailable)
        {
            updateAvailable = _isFirmwareUpdateAvailableForSixAxisSensor;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _isFirmwareUpdateAvailableForSixAxisSensor });
            
            return HidResult.Success;
        }

        [CmifCommand(84)] // 13.0.0+
        // EnableSixAxisSensorUnalteredPassthrough(nn::applet::AppletResourceUserId, nn::hid::SixAxisSensorHandle, u8 enabled)
        public HidResult EnableSixAxisSensorUnalteredPassthrough(
            [ClientProcessId] ulong pid,
            bool enabled,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            _isSixAxisSensorUnalteredPassthroughEnabled = enabled;
            
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle, _isSixAxisSensorUnalteredPassthroughEnabled });

            return HidResult.Success;
        }

        [CmifCommand(85)] // 13.0.0+
        // IsSixAxisSensorUnalteredPassthroughEnabled(nn::applet::AppletResourceUserId, nn::hid::SixAxisSensorHandle) -> u8 enabled
        public HidResult IsSixAxisSensorUnalteredPassthroughEnabled(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool enabled)
        {
            enabled = _isSixAxisSensorUnalteredPassthroughEnabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(87)] // 13.0.0+
        // LoadSixAxisSensorCalibrationParameter(nn::applet::AppletResourceUserId, nn::hid::SixAxisSensorHandle, u64 unknown)
        public HidResult LoadSixAxisSensorCalibrationParameter(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias, 0x744)] Span<SixAxisSensorCalibrationParameter> calibrationParameter)
        {
            // TODO: CalibrationParameter have to be determined.

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(88)] // 13.0.0+
        // GetSixAxisSensorIcInformation(nn::applet::AppletResourceUserId, nn::hid::SixAxisSensorHandle) -> u64 unknown
        public HidResult GetSixAxisSensorIcInformation(
            [ClientProcessId] ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0xC8)] Span<SixAxisSensorIcInformation> icInformation)
        {
            // TODO: IcInformation have to be determined.

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, sixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(91)]
        // ActivateGesture(nn::applet::AppletResourceUserId, int Unknown0)
        public HidResult ActivateGesture(
            [ClientProcessId] ulong pid,
            int unknown0,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, unknown0 });

            return HidResult.Success;
        }

        [CmifCommand(92)]
        // SetGestureOutputRanges(pid, ushort Unknown0)
        public HidResult SetGestureOutputRanges(
            [ClientProcessId] ulong pid,
            ushort unknown0,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { unknown0, appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(100)]
        // SetSupportedNpadStyleSet(pid, nn::applet::AppletResourceUserId, nn::hid::NpadStyleTag)
        public HidResult SetSupportedNpadStyleSet(
            [ClientProcessId] ulong pid,
            NpadStyleTag npadStyleTag,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { pid, appletResourceUserId, controllerType = npadStyleTag });

            HidService.HidImpl.Npads.SupportedStyleTag = npadStyleTag;

            return HidResult.Success;
        }

        [CmifCommand(101)]
        // GetSupportedNpadStyleSet(pid, nn::applet::AppletResourceUserId) -> uint nn::hid::NpadStyleTag
        public HidResult GetSupportedNpadStyleSet(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            out NpadStyleTag npadStyleTag)
        {
            npadStyleTag = HidService.HidImpl.Npads.SupportedStyleTag;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, SupportedStyleSets = HidService.HidImpl.Npads.SupportedStyleTag });

            return HidResult.Success;
        }

        [CmifCommand(102)]
        // SetSupportedNpadIdType(nn::applet::AppletResourceUserId, array<NpadIdType, 9>)
        public HidResult SetSupportedNpadIdType(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer)] Span<NpadIdType> supportedPlayerIds)
        {
            HidService.HidImpl.Npads.ClearSupportedPlayers();

            for (int i = 0; i < supportedPlayerIds.Length; ++i)
            {
                if (HidUtils.IsValidNpadIdType(supportedPlayerIds[i]))
                {
                    HidService.HidImpl.Npads.SetSupportedPlayer(HidUtils.GetIndexFromNpadIdType(supportedPlayerIds[i]));
                }
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, $"{supportedPlayerIds.Length} Players: " + string.Join(",", supportedPlayerIds.ToArray()));

            return HidResult.Success;
        }

        [CmifCommand(103)]
        // ActivateNpad(nn::applet::AppletResourceUserId)
        public HidResult ActivateNpad(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            return ActivateNpadWithRevision(pid, 0, appletResourceUserId);
        }

        [CmifCommand(104)]
        // DeactivateNpad(nn::applet::AppletResourceUserId)
        public HidResult DeactivateNpad(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            HidService.HidImpl.Npads.Active = false;
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(106)]
        // AcquireNpadStyleSetUpdateEventHandle(nn::applet::AppletResourceUserId, uint, ulong) -> nn::sf::NativeHandle
        public HidResult AcquireNpadStyleSetUpdateEventHandle(
            [ClientProcessId] ulong pid,
            NpadIdType npadId,
            AppletResourceUserId appletResourceUserId,
            ulong reserved,
            [CopyHandle] out int eventHandle)
        {
            PlayerIndex playerIndex = HidUtils.GetIndexFromNpadIdType(npadId);

            ref SystemEventType evnt = ref HidService.HidImpl.Npads.GetStyleSetUpdateEvent(playerIndex);
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref evnt);

            // Games expect this event to be signaled after calling this function
            Os.SignalSystemEvent(ref evnt);

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadId, reserved });

            return HidResult.Success;
        }

        [CmifCommand(107)]
        // DisconnectNpad(nn::applet::AppletResourceUserId, uint NpadIdType)
        public HidResult DisconnectNpad(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadId = npadIdType });

            return HidResult.Success;
        }

        [CmifCommand(108)]
        // GetPlayerLedPattern(u32 npad_id) -> u64 led_pattern
        public HidResult GetPlayerLedPattern(NpadIdType npadIdType, out ulong ledPattern)
        {
            ledPattern = npadIdType switch
            {
                NpadIdType.Player1 => 0b0001,
                NpadIdType.Player2 => 0b0011,
                NpadIdType.Player3 => 0b0111,
                NpadIdType.Player4 => 0b1111,
                NpadIdType.Player5 => 0b1001,
                NpadIdType.Player6 => 0b0101,
                NpadIdType.Player7 => 0b1101,
                NpadIdType.Player8 => 0b0110,
                NpadIdType.Unknown => 0b0000,
                NpadIdType.Handheld => 0b0000,
                _ => throw new InvalidOperationException($"{nameof(npadIdType)} contains an invalid value: {npadIdType}"),
            };

            return HidResult.Success;
        }

        [CmifCommand(109)] // 5.0.0+
        // ActivateNpadWithRevision(nn::applet::AppletResourceUserId, ulong revision)
        public HidResult ActivateNpadWithRevision(
            [ClientProcessId] ulong pid,
            int revision,
            AppletResourceUserId appletResourceUserId)
        {
            HidService.HidImpl.Npads.Active = true;

            // Initialize entries to avoid issues with some games.

            List<GamepadInput> emptyGamepadInputs = [];
            List<SixAxisInput> emptySixAxisInputs = [];

            for (int player = 0; player < NpadDevices.MaxControllers; player++)
            {
                GamepadInput gamepadInput = new();
                SixAxisInput sixaxisInput = new();

                gamepadInput.PlayerId = (PlayerIndex)player;
                sixaxisInput.PlayerId = (PlayerIndex)player;

                sixaxisInput.Orientation = new float[9];

                emptyGamepadInputs.Add(gamepadInput);
                emptySixAxisInputs.Add(sixaxisInput);
            }

            for (int entry = 0; entry < HidImpl.SharedMemEntryCount; entry++)
            {
                HidService.HidImpl.Npads.Update(emptyGamepadInputs);
                HidService.HidImpl.Npads.UpdateSixAxis(emptySixAxisInputs);
            }

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, revision });

            return HidResult.Success;
        }

        [CmifCommand(120)]
        // SetNpadJoyHoldType(nn::applet::AppletResourceUserId, ulong NpadJoyHoldType)
        public HidResult SetNpadJoyHoldType(
            [ClientProcessId] ulong pid,
            NpadJoyHoldType npadJoyHoldType,
            AppletResourceUserId appletResourceUserId)
        {
            if (npadJoyHoldType > NpadJoyHoldType.Horizontal)
            {
                throw new InvalidOperationException($"{nameof(npadJoyHoldType)} contains an invalid value: {npadJoyHoldType}");
            }

            foreach (PlayerIndex playerIndex in HidService.HidImpl.Npads.GetSupportedPlayers())
            {
                if (HidUtils.GetNpadIdTypeFromIndex(playerIndex) > NpadIdType.Handheld)
                {
                    return HidResult.InvalidNpadIdType;
                }
            }

            HidService.HidImpl.Npads.JoyHold = npadJoyHoldType;

            return HidResult.Success;
        }

        [CmifCommand(121)]
        // GetNpadJoyHoldType(nn::applet::AppletResourceUserId) -> ulong NpadJoyHoldType
        public HidResult GetNpadJoyHoldType(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            out NpadJoyHoldType npadJoyHoldType)
        {
            npadJoyHoldType = default;
            
            foreach (PlayerIndex playerIndex in HidService.HidImpl.Npads.GetSupportedPlayers())
            {
                if (HidUtils.GetNpadIdTypeFromIndex(playerIndex) > NpadIdType.Handheld)
                {
                    return HidResult.InvalidNpadIdType;
                }
            }

            npadJoyHoldType = HidService.HidImpl.Npads.JoyHold;

            return HidResult.Success;
        }

        [CmifCommand(122)]
        // SetNpadJoyAssignmentModeSingleByDefault(uint HidControllerId, nn::applet::AppletResourceUserId)
        public HidResult SetNpadJoyAssignmentModeSingleByDefault(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId)
        {
            if (HidUtils.IsValidNpadIdType(npadIdType))
            {
                HidService.HidImpl.SharedMemory.Npads[(int)HidUtils.GetIndexFromNpadIdType(npadIdType)].InternalState.JoyAssignmentMode = NpadJoyAssignmentMode.Single;
            }

            return HidResult.Success;
        }

        [CmifCommand(123)]
        // SetNpadJoyAssignmentModeSingle(uint npadIdType, nn::applet::AppletResourceUserId, uint npadJoyDeviceType)
        public HidResult SetNpadJoyAssignmentModeSingle(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            NpadJoyDeviceType npadJoyDeviceType)
        {
            if (HidUtils.IsValidNpadIdType(npadIdType))
            {
                SetNpadJoyAssignmentModeSingleWithDestinationImpl(npadIdType, appletResourceUserId, npadJoyDeviceType, out _, out _);
            }

            return HidResult.Success;
        }

        [CmifCommand(124)]
        // SetNpadJoyAssignmentModeDual(uint npadIdType, nn::applet::AppletResourceUserId)
        public HidResult SetNpadJoyAssignmentModeDual(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId)
        {
            if (HidUtils.IsValidNpadIdType(npadIdType))
            {
                HidService.HidImpl.SharedMemory.Npads[(int)HidUtils.GetIndexFromNpadIdType(npadIdType)].InternalState.JoyAssignmentMode = NpadJoyAssignmentMode.Dual;
            }

            return HidResult.Success;
        }

        [CmifCommand(125)]
        // MergeSingleJoyAsDualJoy(uint npadIdType0, uint npadIdType1, nn::applet::AppletResourceUserId)
        public HidResult MergeSingleJoyAsDualJoy(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType0,
            NpadIdType npadIdType1,
            AppletResourceUserId appletResourceUserId)
        {
            if (HidUtils.IsValidNpadIdType(npadIdType0) && HidUtils.IsValidNpadIdType(npadIdType1))
            {
                Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadIdType0, npadIdType1 });
            }

            return HidResult.Success;
        }

        [CmifCommand(126)]
        // StartLrAssignmentMode(nn::applet::AppletResourceUserId)
        public HidResult StartLrAssignmentMode(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(127)]
        // StopLrAssignmentMode(nn::applet::AppletResourceUserId)
        public HidResult StopLrAssignmentMode(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(128)]
        // SetNpadHandheldActivationMode(nn::applet::AppletResourceUserId, long HidNpadHandheldActivationMode)
        public HidResult SetNpadHandheldActivationMode(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            NpadHandheldActivationMode npadHandheldActivationMode)
        {
            _npadHandheldActivationMode = npadHandheldActivationMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, _npadHandheldActivationMode });

            return HidResult.Success;
        }

        [CmifCommand(129)]
        // GetNpadHandheldActivationMode(nn::applet::AppletResourceUserId) -> long HidNpadHandheldActivationMode
        public HidResult GetNpadHandheldActivationMode(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            out NpadHandheldActivationMode npadHandheldActivationMode)
        {
            npadHandheldActivationMode = _npadHandheldActivationMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, _npadHandheldActivationMode });

            return HidResult.Success;
        }

        [CmifCommand(130)]
        // SwapNpadAssignment(uint OldNpadAssignment, uint NewNpadAssignment, nn::applet::AppletResourceUserId)
        public HidResult SwapNpadAssignment(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType0,
            NpadIdType npadIdType1,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadIdType0, npadIdType1 });

            return HidResult.Success;
        }

        [CmifCommand(131)]
        // IsUnintendedHomeButtonInputProtectionEnabled(uint Unknown0, nn::applet::AppletResourceUserId) ->  bool IsEnabled
        public HidResult IsUnintendedHomeButtonInputProtectionEnabled(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            out bool enabled)
        {
            enabled = _unintendedHomeButtonInputProtectionEnabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadIdType, _unintendedHomeButtonInputProtectionEnabled });

            return HidResult.Success;
        }

        [CmifCommand(132)]
        // EnableUnintendedHomeButtonInputProtection(bool Enable, uint Unknown0, nn::applet::AppletResourceUserId)
        public HidResult EnableUnintendedHomeButtonInputProtection(
            [ClientProcessId] ulong pid,
            bool enabled,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId)
        {
            _unintendedHomeButtonInputProtectionEnabled = enabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadIdType, _unintendedHomeButtonInputProtectionEnabled });

            return HidResult.Success;
        }

        [CmifCommand(133)] // 5.0.0+
        // SetNpadJoyAssignmentModeSingleWithDestination(uint npadIdType, uint npadJoyDeviceType, nn::applet::AppletResourceUserId) -> bool npadIdTypeIsSet, uint npadIdTypeSet
        public HidResult SetNpadJoyAssignmentModeSingleWithDestination(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            NpadJoyDeviceType npadJoyDeviceType,
            out bool npadIdTypeIsSet,
            out NpadIdType npadIdTypeSet)
        {
            npadIdTypeIsSet = false;
            npadIdTypeSet = default;
            
            if (HidUtils.IsValidNpadIdType(npadIdType))
            {
                SetNpadJoyAssignmentModeSingleWithDestinationImpl(npadIdType, appletResourceUserId, npadJoyDeviceType, out npadIdTypeSet, out npadIdTypeIsSet);
            }

            return HidResult.Success;
        }

        private void SetNpadJoyAssignmentModeSingleWithDestinationImpl(NpadIdType npadIdType, AppletResourceUserId appletResourceUserId, NpadJoyDeviceType npadJoyDeviceType, out NpadIdType npadIdTypeSet, out bool npadIdTypeIsSet)
        {
            npadIdTypeSet = default;
            npadIdTypeIsSet = false;

            HidService.HidImpl.SharedMemory.Npads[(int)HidUtils.GetIndexFromNpadIdType(npadIdType)].InternalState.JoyAssignmentMode = NpadJoyAssignmentMode.Single;

            // TODO: Service seems to use the npadJoyDeviceType to find the nearest other Npad available and merge them to dual.
            //       If one is found, it returns the npadIdType of the other Npad and a bool.
            //       If not, it returns nothing.
        }

        [CmifCommand(134)] // 6.1.0+
        // SetNpadUseAnalogStickUseCenterClamp(bool Enable, nn::applet::AppletResourceUserId)
        public HidResult SetNpadUseAnalogStickUseCenterClamp(
            [ClientProcessId] ulong pid,
            bool clampEnabled,
            AppletResourceUserId appletResourceUserId)
        {
            _npadAnalogStickCenterClampEnabled = clampEnabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { pid, appletResourceUserId, _npadAnalogStickCenterClampEnabled });

            return HidResult.Success;
        }

        [CmifCommand(200)]
        // GetVibrationDeviceInfo(nn::hid::VibrationDeviceHandle) -> nn::hid::VibrationDeviceInfo
        public HidResult GetVibrationDeviceInfo(VibrationDeviceHandle deviceHandle, out VibrationDeviceInfo deviceInfo)
        {
            deviceInfo = default;
            
            NpadStyleIndex deviceType = (NpadStyleIndex)deviceHandle.NpadStyleIndex;
            NpadIdType npadIdType = (NpadIdType)deviceHandle.PlayerNumber;

            if (!HidUtils.IsValidNpadIdType(npadIdType))
            {
                return HidResult.InvalidNpadIdType;
            }

            if (deviceHandle.DeviceIndex > 1)
            {
                return HidResult.InvalidDeviceIndex;
            }

            VibrationDeviceType vibrationDeviceType = VibrationDeviceType.None;

            if (Enum.IsDefined(deviceType))
            {
                vibrationDeviceType = VibrationDeviceType.LinearResonantActuator;
            }
            else if ((uint)deviceType == 8)
            {
                vibrationDeviceType = VibrationDeviceType.GcErm;
            }

            VibrationDevicePosition vibrationDevicePosition = VibrationDevicePosition.None;

            if (vibrationDeviceType == VibrationDeviceType.LinearResonantActuator)
            {
                if (deviceHandle.DeviceIndex == 0)
                {
                    vibrationDevicePosition = VibrationDevicePosition.Left;
                }
                else if (deviceHandle.DeviceIndex == 1)
                {
                    vibrationDevicePosition = VibrationDevicePosition.Right;
                }
                else
                {
                    throw new InvalidOperationException($"{nameof(deviceHandle.DeviceIndex)} contains an invalid value: {deviceHandle.DeviceIndex}");
                }
            }

            deviceInfo = new()
            {
                DeviceType = vibrationDeviceType,
                Position = vibrationDevicePosition,
            };

            return HidResult.Success;
        }

        [CmifCommand(201)]
        // SendVibrationValue(nn::hid::VibrationDeviceHandle, nn::hid::VibrationValue, nn::applet::AppletResourceUserId)
        public HidResult SendVibrationValue(
            [ClientProcessId] ulong pid,
            VibrationDeviceHandle deviceHandle,
            VibrationValue vibrationValue,
            AppletResourceUserId appletResourceUserId)
        {
            Dictionary<byte, VibrationValue> dualVibrationValues = new()
            {
                [deviceHandle.DeviceIndex] = vibrationValue,
            };

            HidService.HidImpl.Npads.UpdateRumbleQueue((PlayerIndex)deviceHandle.PlayerNumber, dualVibrationValues);

            return HidResult.Success;
        }

        [CmifCommand(202)]
        // GetActualVibrationValue(nn::hid::VibrationDeviceHandle, nn::applet::AppletResourceUserId) -> nn::hid::VibrationValue
        public HidResult GetActualVibrationValue(
            [ClientProcessId] ulong pid,
            VibrationDeviceHandle deviceHandle,
            AppletResourceUserId appletResourceUserId,
            out VibrationValue vibrationValue)
        {
            vibrationValue = HidService.HidImpl.Npads.GetLastVibrationValue((PlayerIndex)deviceHandle.PlayerNumber, deviceHandle.DeviceIndex);

            return HidResult.Success;
        }

        [CmifCommand(203)]
        // CreateActiveVibrationDeviceList() -> object<nn::hid::IActiveVibrationDeviceList>
        public HidResult CreateActiveVibrationDeviceList(out IActiveVibrationDeviceList activeVibrationDeviceList)
        {
            activeVibrationDeviceList = new ActiveVibrationDeviceList();

            return HidResult.Success;
        }

        [CmifCommand(204)]
        // PermitVibration(bool Enable)
        public HidResult PermitVibration(bool permitted)
        {
            _vibrationPermitted = permitted;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { _vibrationPermitted });

            return HidResult.Success;
        }

        [CmifCommand(205)]
        // IsVibrationPermitted() -> bool IsEnabled
        public HidResult IsVibrationPermitted(out bool permitted)
        {
            permitted = _vibrationPermitted;

            return HidResult.Success;
        }

        [CmifCommand(206)]
        // SendVibrationValues(nn::applet::AppletResourceUserId, buffer<array<nn::hid::VibrationDeviceHandle>, type: 9>, buffer<array<nn::hid::VibrationValue>, type: 9>)
        public HidResult SendVibrationValues(
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer)] Span<VibrationDeviceHandle> vibrationDeviceHandles,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer)] Span<VibrationValue> vibrationValues)
        {
            if (!vibrationDeviceHandles.IsEmpty && vibrationValues.Length == vibrationDeviceHandles.Length)
            {
                Dictionary<byte, VibrationValue> dualVibrationValues = new();
                PlayerIndex currentIndex = (PlayerIndex)vibrationDeviceHandles[0].PlayerNumber;

                for (int deviceCounter = 0; deviceCounter < vibrationDeviceHandles.Length; deviceCounter++)
                {
                    PlayerIndex index = (PlayerIndex)vibrationDeviceHandles[deviceCounter].PlayerNumber;
                    byte position = vibrationDeviceHandles[deviceCounter].DeviceIndex;

                    if (index != currentIndex || dualVibrationValues.Count == 2)
                    {
                        HidService.HidImpl.Npads.UpdateRumbleQueue(currentIndex, dualVibrationValues);
                        dualVibrationValues = new Dictionary<byte, VibrationValue>();
                    }

                    dualVibrationValues[position] = vibrationValues[deviceCounter];
                    currentIndex = index;
                }

                HidService.HidImpl.Npads.UpdateRumbleQueue(currentIndex, dualVibrationValues);
            }

            return HidResult.Success;
        }

        [CmifCommand(207)] // 4.0.0+
        // SendVibrationGcErmCommand(nn::hid::VibrationDeviceHandle, nn::hid::VibrationGcErmCommand, nn::applet::AppletResourceUserId)
        public HidResult SendVibrationGcErmCommand(
            [ClientProcessId] ulong pid,
            VibrationDeviceHandle vibrationDeviceHandle,
            AppletResourceUserId appletResourceUserId,
            VibrationGcErmCommand vibrationGcErmCommand)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, vibrationDeviceHandle, vibrationGcErmCommand });

            return HidResult.Success;
        }

        [CmifCommand(208)] // 4.0.0+
        // GetActualVibrationGcErmCommand(nn::hid::VibrationDeviceHandle, nn::applet::AppletResourceUserId) -> nn::hid::VibrationGcErmCommand
        public HidResult GetActualVibrationGcErmCommand(
            [ClientProcessId] ulong pid,
            VibrationDeviceHandle vibrationDeviceHandle,
            AppletResourceUserId appletResourceUserId,
            out VibrationGcErmCommand vibrationGcErmCommand)
        {
            vibrationGcErmCommand = _vibrationGcErmCommand;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, vibrationDeviceHandle, _vibrationGcErmCommand });

            return HidResult.Success;
        }

        [CmifCommand(209)] // 4.0.0+
        // BeginPermitVibrationSession(nn::applet::AppletResourceUserId)
        public HidResult BeginPermitVibrationSession(AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(210)] // 4.0.0+
        // EndPermitVibrationSession()
        public HidResult EndPermitVibrationSession()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid);

            return HidResult.Success;
        }

        [CmifCommand(211)] // 7.0.0+
        // IsVibrationDeviceMounted(nn::hid::VibrationDeviceHandle, nn::applet::AppletResourceUserId)
        public HidResult IsVibrationDeviceMounted(
            [ClientProcessId] ulong pid,
            VibrationDeviceHandle vibrationDeviceHandle,
            AppletResourceUserId appletResourceUserId,
            out bool isMounted)
        {
            // NOTE: Service use vibrationDeviceHandle to get the PlayerIndex.
            //       And return false if (npadIdType >= (NpadIdType)8 && npadIdType != NpadIdType.Handheld && npadIdType != NpadIdType.Unknown)

            isMounted = true;

            return HidResult.Success;
        }

        [CmifCommand(300)]
        // ActivateConsoleSixAxisSensor(nn::applet::AppletResourceUserId)
        public HidResult ActivateConsoleSixAxisSensor(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(301)]
        // StartConsoleSixAxisSensor(nn::hid::ConsoleSixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult StartConsoleSixAxisSensor(
            [ClientProcessId] ulong pid,
            ConsoleSixAxisSensorHandle consoleSixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, consoleSixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(302)]
        // StopConsoleSixAxisSensor(nn::hid::ConsoleSixAxisSensorHandle, nn::applet::AppletResourceUserId)
        public HidResult StopConsoleSixAxisSensor(
            [ClientProcessId] ulong pid,
            ConsoleSixAxisSensorHandle consoleSixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, consoleSixAxisSensorHandle });

            return HidResult.Success;
        }

        [CmifCommand(303)] // 5.0.0+
        // ActivateSevenSixAxisSensor(nn::applet::AppletResourceUserId)
        public HidResult ActivateSevenSixAxisSensor(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(304)] // 5.0.0+
        // StartSevenSixAxisSensor(nn::applet::AppletResourceUserId)
        public HidResult StartSevenSixAxisSensor(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(305)] // 5.0.0+
        // StopSevenSixAxisSensor(nn::applet::AppletResourceUserId)
        public HidResult StopSevenSixAxisSensor(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(306)] // 5.0.0+
        // InitializeSevenSixAxisSensor(array<nn::sf::NativeHandle>, ulong Counter0, array<nn::sf::NativeHandle>, ulong Counter1, nn::applet::AppletResourceUserId)
        public HidResult InitializeSevenSixAxisSensor(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            ulong transferMemorySize0,
            ulong transferMemorySize1,
            [CopyHandle] int transferMemoryHandle0,
            [CopyHandle] int transferMemoryHandle1)
        {
            // TODO: Determine if array<nn::sf::NativeHandle> is a buffer or not...

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, transferMemorySize0, transferMemorySize1 });

            return HidResult.Success;
        }

        [CmifCommand(307)] // 5.0.0+
        // FinalizeSevenSixAxisSensor(nn::applet::AppletResourceUserId)
        public HidResult FinalizeSevenSixAxisSensor(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(308)] // 5.0.0+
        // SetSevenSixAxisSensorFusionStrength(float Strength, nn::applet::AppletResourceUserId)
        public HidResult SetSevenSixAxisSensorFusionStrength(
            [ClientProcessId] ulong pid,
            float fusionStrength,
            AppletResourceUserId appletResourceUserId)
        {
            _sevenSixAxisSensorFusionStrength = fusionStrength;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, _sevenSixAxisSensorFusionStrength });

            return HidResult.Success;
        }

        [CmifCommand(309)] // 5.0.0+
        // GetSevenSixAxisSensorFusionStrength(nn::applet::AppletResourceUserId) -> float Strength
        public HidResult GetSevenSixAxisSensorFusionStrength(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            out float fusionStrength)
        {
            fusionStrength = _sevenSixAxisSensorFusionStrength;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, _sevenSixAxisSensorFusionStrength });

            return HidResult.Success;
        }

        [CmifCommand(310)] // 6.0.0+
        // ResetSevenSixAxisSensorTimestamp(pid, nn::applet::AppletResourceUserId)
        public HidResult ResetSevenSixAxisSensorTimestamp(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(400)]
        // IsUsbFullKeyControllerEnabled() -> bool IsEnabled
        public HidResult IsUsbFullKeyControllerEnabled(out bool enabled)
        {
            enabled = _usbFullKeyControllerEnabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { _usbFullKeyControllerEnabled });

            return HidResult.Success;
        }

        [CmifCommand(401)]
        // EnableUsbFullKeyController(bool Enable)
        public HidResult EnableUsbFullKeyController(bool enabled)
        {
            _usbFullKeyControllerEnabled = enabled;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { _usbFullKeyControllerEnabled });

            return HidResult.Success;
        }

        [CmifCommand(402)]
        // IsUsbFullKeyControllerConnected(uint Unknown0) -> bool Connected
        public HidResult IsUsbFullKeyControllerConnected(NpadIdType npadIdType, out bool connected)
        {
            connected = true; //FullKeyController is always connected ?

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { npadIdType, Connected = true });

            return HidResult.Success;
        }

        [CmifCommand(403)] // 4.0.0+
        // HasBattery(uint NpadId) -> bool HasBattery
        public HidResult HasBattery(NpadIdType npadIdType, out bool hasBattery)
        {
            hasBattery = true; //Npad always got a battery ?

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { npadIdType, HasBattery = true });

            return HidResult.Success;
        }

        [CmifCommand(404)] // 4.0.0+
        // HasLeftRightBattery(uint NpadId) -> bool HasLeftBattery, bool HasRightBattery
        public HidResult HasLeftRightBattery(NpadIdType npadIdType, out bool hasLeftBattery, out bool hasRightBattery)
        {
            hasLeftBattery = true; //Npad always got a left battery ?
            hasRightBattery = true; //Npad always got a right battery ?

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { npadIdType, HasLeftBattery = true, HasRightBattery = true });

            return HidResult.Success;
        }

        [CmifCommand(405)] // 4.0.0+
        // GetNpadInterfaceType(uint NpadId) -> uchar InterfaceType
        public HidResult GetNpadInterfaceType(NpadIdType npadIdType, out NpadInterfaceType npadInterfaceType)
        {
            npadInterfaceType = 0; // we just return invalid?

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { npadIdType, NpadInterfaceType = 0 });

            return HidResult.Success;
        }

        [CmifCommand(406)] // 4.0.0+
        // GetNpadLeftRightInterfaceType(uint NpadId) -> uchar LeftInterfaceType, uchar RightInterfaceType
        public HidResult GetNpadLeftRightInterfaceType(
            NpadIdType npadIdType,
            out NpadInterfaceType npadLeftInterfaceType,
            out NpadInterfaceType npadRightInterfaceType)
        {
            npadLeftInterfaceType = 0; // we just return invalid?
            npadRightInterfaceType = 0; // we just return invalid?

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { npadIdType, LeftInterfaceType = 0, RightInterfaceType = 0 });

            return HidResult.Success;
        }

        [CmifCommand(500)] // 5.0.0+
        // GetPalmaConnectionHandle(uint Unknown0, nn::applet::AppletResourceUserId) -> nn::hid::PalmaConnectionHandle
        public HidResult GetPalmaConnectionHandle(
            [ClientProcessId] ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            out DeviceHandle palmaConnectionHandle)
        {
            palmaConnectionHandle = default;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, npadIdType, palmaConnectionHandle });

            return HidResult.Success;
        }

        [CmifCommand(501)] // 5.0.0+
        // InitializePalma(nn::hid::PalmaConnectionHandle)
        public HidResult InitializePalma(DeviceHandle palmaConnectionHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle });

            Os.SignalSystemEvent(ref _palmaOperationCompleteEvent);
            return HidResult.Success;
        }

        [CmifCommand(502)] // 5.0.0+
        // AcquirePalmaOperationCompleteEvent(nn::hid::PalmaConnectionHandle) -> nn::sf::NativeHandle
        public HidResult AcquirePalmaOperationCompleteEvent(DeviceHandle palmaConnectionHandle, [CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _palmaOperationCompleteEvent);

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle });

            return HidResult.Success;
        }

        [CmifCommand(503)] // 5.0.0+
        // GetPalmaOperationInfo(nn::hid::PalmaConnectionHandle) -> long Unknown0, buffer<Unknown>
        public HidResult GetPalmaOperationInfo(
            DeviceHandle palmaConnectionHandle,
            out PalmaOperationType operationType,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            operationType = PalmaOperationType.PlayActivity;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle, operationType });

            return HidResult.Success;
        }

        [CmifCommand(504)] // 5.0.0+
        // PlayPalmaActivity(nn::hid::PalmaConnectionHandle, ulong Unknown0)
        public HidResult PlayPalmaActivity(DeviceHandle palmaConnectionHandle, ulong unknown)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle, unknown });

            Os.SignalSystemEvent(ref _palmaOperationCompleteEvent);

            return HidResult.Success;
        }

        [CmifCommand(505)] // 5.0.0+
        // SetPalmaFrModeType(nn::hid::PalmaConnectionHandle, ulong FrModeType)
        public HidResult SetPalmaFrModeType(DeviceHandle palmaConnectionHandle, PalmaFrModeType frModeType)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle, frModeType });

            Os.SignalSystemEvent(ref _palmaOperationCompleteEvent);

            return HidResult.Success;
        }

        [CmifCommand(506)] // 5.0.0+
        // ReadPalmaStep(nn::hid::PalmaConnectionHandle)
        public HidResult ReadPalmaStep(DeviceHandle palmaConnectionHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle });

            return HidResult.Success;
        }

        [CmifCommand(507)] // 5.0.0+
        // EnablePalmaStep(nn::hid::PalmaConnectionHandle, bool Enable)
        public HidResult EnablePalmaStep(bool enabled, DeviceHandle palmaConnectionHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle, enabled });

            Os.SignalSystemEvent(ref _palmaOperationCompleteEvent);

            return HidResult.Success;
        }

        [CmifCommand(508)] // 5.0.0+
        // ResetPalmaStep(nn::hid::PalmaConnectionHandle)
        public HidResult ResetPalmaStep(DeviceHandle palmaConnectionHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle });

            Os.SignalSystemEvent(ref _palmaOperationCompleteEvent);

            return HidResult.Success;
        }

        [CmifCommand(509)] // 5.0.0+
        // ReadPalmaApplicationSection(nn::hid::PalmaConnectionHandle, ulong Unknown0, ulong Unknown1)
        public HidResult ReadPalmaApplicationSection(
            DeviceHandle palmaConnectionHandle,
            ulong unknown,
            ulong size)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle, unknown, size });

            return HidResult.Success;
        }

        [CmifCommand(510)] // 5.0.0+
        // WritePalmaApplicationSection(nn::hid::PalmaConnectionHandle, ulong Unknown0, ulong Unknown1, nn::hid::PalmaApplicationSectionAccessBuffer)
        public HidResult WritePalmaApplicationSection(
            DeviceHandle palmaConnectionHandle,
            ulong unknown,
            ulong size,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x100)] Span<PalmaApplicationSectionAccessBuffer> buffer)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle, unknown, size });

            Os.SignalSystemEvent(ref _palmaOperationCompleteEvent);

            return HidResult.Success;
        }

        [CmifCommand(511)] // 5.0.0+
        // ReadPalmaUniqueCode(nn::hid::PalmaConnectionHandle)
        public HidResult ReadPalmaUniqueCode(DeviceHandle palmaConnectionHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle });

            return HidResult.Success;
        }

        [CmifCommand(512)] // 5.0.0+
        // SetPalmaUniqueCodeInvalid(nn::hid::PalmaConnectionHandle)
        public HidResult SetPalmaUniqueCodeInvalid(DeviceHandle palmaConnectionHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { palmaConnectionHandle });

            return HidResult.Success;
        }

        [CmifCommand(522)] // 5.1.0+
        // SetIsPalmaAllConnectable(nn::applet::AppletResourceUserId, bool, pid)
        public HidResult SetIsPalmaAllConnectable(
            [ClientProcessId] ulong pid,
            bool isAllConnectable,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { isAllConnectable, appletResourceUserId });

            return HidResult.Success;
        }

        [CmifCommand(525)] // 5.1.0+
        // SetPalmaBoostMode(bool)
        public HidResult SetPalmaBoostMode(bool boostModeEnabled)
        {
            // NOTE: Stubbed in system module.

            return HidResult.Success;
        }

        [CmifCommand(1000)]
        // SetNpadCommunicationMode(long CommunicationMode, nn::applet::AppletResourceUserId)
        public HidResult SetNpadCommunicationMode(
            [ClientProcessId] ulong pid,
            AppletResourceUserId appletResourceUserId,
            NpadCommunicationMode npadCommunicationMode)
        {
            _npadCommunicationMode = npadCommunicationMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, _npadCommunicationMode });

            return HidResult.Success;
        }

        [CmifCommand(1001)]
        // GetNpadCommunicationMode() -> long CommunicationMode
        public HidResult GetNpadCommunicationMode(out NpadCommunicationMode npadCommunicationMode)
        {
            npadCommunicationMode = _npadCommunicationMode;

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { _npadCommunicationMode });

            return HidResult.Success;
        }

        [CmifCommand(1002)] // 9.0.0+
        // SetTouchScreenConfiguration(nn::hid::TouchScreenConfigurationForNx, nn::applet::AppletResourceUserId)
        public HidResult SetTouchScreenConfiguration(
            [ClientProcessId] ulong pid,
            TouchScreenConfigurationForNx touchScreenConfigurationForNx,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { appletResourceUserId, touchScreenConfigurationForNx });

            return HidResult.Success;
        }

        [CmifCommand(1004)] // 17.0.0+
        // SetTouchScreenResolution(int width, int height, nn::applet::AppletResourceUserId)
        public HidResult SetTouchScreenOutputRanges(
            [ClientProcessId] ulong pid,
            int width,
            int height,
            AppletResourceUserId appletResourceUserId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { width, height, appletResourceUserId });

            return HidResult.Success;
        }

        public void Dispose()
        {
            Os.DestroySystemEvent(ref _xpadIdEvent);
            Os.DestroySystemEvent(ref _palmaOperationCompleteEvent);
        }
    }
}
