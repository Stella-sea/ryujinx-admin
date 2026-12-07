using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Hid.Types.SixAxis;
using Ryujinx.Horizon.Sdk.Hid.Types.TouchScreen;
using Ryujinx.Horizon.Sdk.Hid.Types.Vibration;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Hid
{
    interface IHidServer : IServiceObject
    {
        public HidResult CreateAppletResource(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            out IAppletResource appletResource);
        
        public HidResult ActivateDebugPad(
            ulong pid, 
            AppletResourceUserId appletResourceUserId);
        
        public HidResult ActivateTouchScreen(
            ulong pid,
            AppletResourceUserId appletResourceUserId);
        
        public HidResult ActivateMouse(
            ulong pid,
            AppletResourceUserId appletResourceUserId);
        
        public HidResult ActivateDebugMouse(
            ulong pid, 
            AppletResourceUserId appletResourceUserId);
        
        public HidResult ActivateKeyboard(
            ulong pid,
            AppletResourceUserId appletResourceUserId);
        
        public HidResult SendKeyboardLockKeyEvent(
            ulong pid, 
            KeyboardLockKeyEvent flags, 
            AppletResourceUserId appletResourceUserId);
        
        public HidResult AcquireXpadIdEventHandle(ulong xpadId, out int eventHandle);
        public HidResult ReleaseXpadIdEventHandle(ulong xpadId);
        public HidResult ActivateXpad(
            ulong pid,
            uint basicXpadId, 
            AppletResourceUserId appletResourceUserId);
        
        public HidResult GetXpadIds(out long count, Span<uint> ids);
        public HidResult ActivateJoyXpad(uint joyXpadId);
        public HidResult GetJoyXpadLifoHandle(uint joyXpadId, out int lifoHandle);
        public HidResult GetJoyXpadIds(out long count, Span<uint> ids);
        public HidResult ActivateSixAxisSensor(uint basicXpadId);
        public HidResult DeactivateSixAxisSensor(uint basicXpadId);
        public HidResult GetSixAxisSensorLifoHandle(uint basicXpadId, out int lifoHandle);
        public HidResult ActivateJoySixAxisSensor(uint joyXpadId);
        public HidResult DeactivateJoySixAxisSensor(uint joyXpadId);
        public HidResult GetJoySixAxisSensorLifoHandle(uint joyXpadId, out int lifoHandle);
        public HidResult StartSixAxisSensor(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);
        
        public HidResult StopSixAxisSensor(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult IsSixAxisSensorFusionEnabled(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool isEnabled);

        public HidResult EnableSixAxisSensorFusion(
            ulong pid,
            bool enabled,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetSixAxisSensorFusionParameters(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            float revisePower,
            float reviseRange,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetSixAxisSensorFusionParameters(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out float revisePower,
            out float reviseRange);

        public HidResult ResetSixAxisSensorFusionParameters(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetAccelerometerParameters(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            float x,
            float y,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetAccelerometerParameters(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out float x,
            out float y);

        public HidResult ResetAccelerometerParameters(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetAccelerometerPlayMode(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AccelerometerPlayMode accelerometerPlayMode,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetAccelerometerPlayMode(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out AccelerometerPlayMode accelerometerPlayMode);

        public HidResult ResetAccelerometerPlayMode(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetGyroscopeZeroDriftMode(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            GyroscopeZeroDriftMode gyroscopeZeroDriftMode,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetGyroscopeZeroDriftMode(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out GyroscopeZeroDriftMode gyroscopeZeroDriftMode);

        public HidResult ResetGyroscopeZeroDriftMode(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult IsSixAxisSensorAtRest(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool isAtRest);

        public HidResult IsFirmwareUpdateAvailableForSixAxisSensor(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool updateAvailable);

        public HidResult EnableSixAxisSensorUnalteredPassthrough(
            ulong pid,
            bool enabled,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult IsSixAxisSensorUnalteredPassthroughEnabled(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            out bool enabled);

        public HidResult LoadSixAxisSensorCalibrationParameter(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            Span<SixAxisSensorCalibrationParameter> calibrationParameter);

        public HidResult GetSixAxisSensorIcInformation(
            ulong pid,
            SixAxisSensorHandle sixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId,
            Span<SixAxisSensorIcInformation> icInformation);

        public HidResult ActivateGesture(
            ulong pid,
            int unknown0,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetGestureOutputRanges(
            ulong pid,
            ushort unknown0,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetSupportedNpadStyleSet(
            ulong pid,
            NpadStyleTag npadStyleTag,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetSupportedNpadStyleSet(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            out NpadStyleTag npadStyleTag);

        public HidResult SetSupportedNpadIdType(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            Span<NpadIdType> supportedPlayerIds);
        
        public HidResult ActivateNpad(
            ulong pid,
            AppletResourceUserId appletResourceUserId);
        
        public HidResult DeactivateNpad(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult AcquireNpadStyleSetUpdateEventHandle(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            ulong reserved,
            out int eventHandle);

        public HidResult DisconnectNpad(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetPlayerLedPattern(NpadIdType npadIdType, out ulong ledPattern);
        public HidResult ActivateNpadWithRevision(
            ulong pid,
            int revision,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetNpadJoyHoldType(
            ulong pid,
            NpadJoyHoldType npadJoyHoldType,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetNpadJoyHoldType(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            out NpadJoyHoldType npadJoyHoldType);

        public HidResult SetNpadJoyAssignmentModeSingleByDefault(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetNpadJoyAssignmentModeSingle(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            NpadJoyDeviceType npadJoyDeviceType);

        public HidResult SetNpadJoyAssignmentModeDual(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId);

        public HidResult MergeSingleJoyAsDualJoy(
            ulong pid,
            NpadIdType npadIdType0,
            NpadIdType npadIdType1,
            AppletResourceUserId appletResourceUserId);

        public HidResult StartLrAssignmentMode(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult StopLrAssignmentMode(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetNpadHandheldActivationMode(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            NpadHandheldActivationMode npadHandheldActivationMode);

        public HidResult GetNpadHandheldActivationMode(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            out NpadHandheldActivationMode npadHandheldActivationMode);

        public HidResult SwapNpadAssignment(
            ulong pid,
            NpadIdType npadIdType0,
            NpadIdType npadIdType1,
            AppletResourceUserId appletResourceUserId);

        public HidResult IsUnintendedHomeButtonInputProtectionEnabled(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            out bool enabled);

        public HidResult EnableUnintendedHomeButtonInputProtection(
            ulong pid,
            bool enabled,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetNpadJoyAssignmentModeSingleWithDestination(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            NpadJoyDeviceType npadJoyDeviceType,
            out bool npadIdTypeIsSet,
            out NpadIdType npadIdTypeSet);

        public HidResult SetNpadUseAnalogStickUseCenterClamp(
            ulong pid,
            bool clampEnabled,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetVibrationDeviceInfo(VibrationDeviceHandle deviceHandle, out VibrationDeviceInfo deviceInfo);
        public HidResult SendVibrationValue(
            ulong pid,
            VibrationDeviceHandle deviceHandle,
            VibrationValue vibrationValue,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetActualVibrationValue(
            ulong pid,
            VibrationDeviceHandle deviceHandle,
            AppletResourceUserId appletResourceUserId,
            out VibrationValue vibrationValue);
        
        public HidResult CreateActiveVibrationDeviceList(out IActiveVibrationDeviceList activeVibrationDeviceList);
        public HidResult PermitVibration(bool permitted);
        public HidResult IsVibrationPermitted(out bool permitted);
        public HidResult SendVibrationValues(
            AppletResourceUserId appletResourceUserId,
            Span<VibrationDeviceHandle> vibrationDeviceHandles,
            Span<VibrationValue> vibrationValues);

        public HidResult SendVibrationGcErmCommand(
            ulong pid,
            VibrationDeviceHandle vibrationDeviceHandle,
            AppletResourceUserId appletResourceUserId,
            VibrationGcErmCommand vibrationGcErmCommand);

        public HidResult GetActualVibrationGcErmCommand(
            ulong pid,
            VibrationDeviceHandle vibrationDeviceHandle,
            AppletResourceUserId appletResourceUserId,
            out VibrationGcErmCommand vibrationGcErmCommand);

        public HidResult BeginPermitVibrationSession(AppletResourceUserId appletResourceUserId);
        public HidResult EndPermitVibrationSession();
        public HidResult IsVibrationDeviceMounted(
            ulong pid,
            VibrationDeviceHandle vibrationDeviceHandle,
            AppletResourceUserId appletResourceUserId,
            out bool isMounted);

        public HidResult ActivateConsoleSixAxisSensor(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult StartConsoleSixAxisSensor(
            ulong pid,
            ConsoleSixAxisSensorHandle consoleSixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult StopConsoleSixAxisSensor(
            ulong pid,
            ConsoleSixAxisSensorHandle consoleSixAxisSensorHandle,
            AppletResourceUserId appletResourceUserId);

        public HidResult ActivateSevenSixAxisSensor(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult StartSevenSixAxisSensor(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult StopSevenSixAxisSensor(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult InitializeSevenSixAxisSensor(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            ulong transferMemorySize0,
            ulong transferMemorySize1,
            int transferMemoryHandle0,
            int transferMemoryHandle1);

        public HidResult FinalizeSevenSixAxisSensor(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetSevenSixAxisSensorFusionStrength(
            ulong pid,
            float fusionStrength,
            AppletResourceUserId appletResourceUserId);

        public HidResult GetSevenSixAxisSensorFusionStrength(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            out float fusionStrength);

        public HidResult ResetSevenSixAxisSensorTimestamp(
            ulong pid,
            AppletResourceUserId appletResourceUserId);

        public HidResult IsUsbFullKeyControllerEnabled(out bool enabled);
        public HidResult EnableUsbFullKeyController(bool enabled);
        public HidResult IsUsbFullKeyControllerConnected(NpadIdType npadIdType, out bool connected);
        public HidResult HasBattery(NpadIdType npadIdType, out bool hasBattery);
        public HidResult HasLeftRightBattery(NpadIdType npadIdType, out bool hasLeftBattery, out bool hasRightBattery);
        public HidResult GetNpadInterfaceType(NpadIdType npadIdType, out NpadInterfaceType npadInterfaceType);
        public HidResult GetNpadLeftRightInterfaceType(
            NpadIdType npadIdType,
            out NpadInterfaceType npadLeftInterfaceType,
            out NpadInterfaceType npadRightInterfaceType);

        public HidResult GetPalmaConnectionHandle(
            ulong pid,
            NpadIdType npadIdType,
            AppletResourceUserId appletResourceUserId,
            out DeviceHandle palmaConnectionHandle);

        public HidResult InitializePalma(DeviceHandle palmaConnectionHandle);
        public HidResult AcquirePalmaOperationCompleteEvent(DeviceHandle palmaConnectionHandle, out int eventHandle);


        public HidResult GetPalmaOperationInfo(
            DeviceHandle palmaConnectionHandle,
            out PalmaOperationType operationType,
            Span<byte> buffer);
        
        public HidResult PlayPalmaActivity(DeviceHandle palmaConnectionHandle, ulong unknown);
        public HidResult SetPalmaFrModeType(DeviceHandle palmaConnectionHandle, PalmaFrModeType frModeType);
        public HidResult ReadPalmaStep(DeviceHandle palmaConnectionHandle);
        public HidResult EnablePalmaStep(bool enabled, DeviceHandle palmaConnectionHandle);
        public HidResult ResetPalmaStep(DeviceHandle palmaConnectionHandle);
        public HidResult ReadPalmaApplicationSection(
            DeviceHandle palmaConnectionHandle,
            ulong unknown,
            ulong size);

        public HidResult WritePalmaApplicationSection(
            DeviceHandle palmaConnectionHandle,
            ulong unknown,
            ulong size,
            Span<PalmaApplicationSectionAccessBuffer> buffer);
        
        public HidResult ReadPalmaUniqueCode(DeviceHandle palmaConnectionHandle);
        public HidResult SetPalmaUniqueCodeInvalid(DeviceHandle palmaConnectionHandle);
        public HidResult SetIsPalmaAllConnectable(
            ulong pid,
            bool isAllConnectable,
            AppletResourceUserId appletResourceUserId);

        public HidResult SetPalmaBoostMode(bool boostModeEnabled);

        public HidResult SetNpadCommunicationMode(
            ulong pid,
            AppletResourceUserId appletResourceUserId,
            NpadCommunicationMode npadCommunicationMode);
        
        public HidResult GetNpadCommunicationMode(out NpadCommunicationMode npadCommunicationMode);
        public HidResult SetTouchScreenConfiguration(
            ulong pid,
            TouchScreenConfigurationForNx touchScreenConfigurationForNx,
            AppletResourceUserId appletResourceUserId);
        
        public HidResult SetTouchScreenOutputRanges(
            ulong pid,
            int width,
            int height,
            AppletResourceUserId appletResourceUserId);
    }
}
