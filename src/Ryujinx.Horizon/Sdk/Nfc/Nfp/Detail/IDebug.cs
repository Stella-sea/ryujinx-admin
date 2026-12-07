using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail
{
    interface IDebug : IServiceObject
    {
        public NfpResult Initialize(
            AppletResourceUserId uid,
            ulong pid,
            ulong pidPlaceholder,
            Span<RequiredMcuVersionData> requiredMcuVersionData);
        
        public NfpResult Finalize();
        public NfpResult ListDevices(out int count, Span<DeviceHandle> buffer);
        public NfpResult StartDetection(DeviceHandle deviceHandle);
        public NfpResult StopDetection(DeviceHandle deviceHandle);
        public NfpResult Mount(DeviceHandle deviceHandle, DeviceType deviceType, MountTarget mountTarget);
        public NfpResult Unmount(DeviceHandle deviceHandle);
        public NfpResult OpenApplicationArea(DeviceHandle deviceHandle, uint applicationAreaId);
        public NfpResult GetApplicationArea(DeviceHandle deviceHandle, out uint size, Span<byte> buffer);
        public NfpResult SetApplicationArea(DeviceHandle deviceHandle, Span<byte> buffer);
        public NfpResult Flush(DeviceHandle deviceHandle);
        public NfpResult Restore(DeviceHandle deviceHandle);
        public NfpResult CreateApplicationArea(DeviceHandle deviceHandle, uint applicationAreaId, Span<byte> buffer);
        public NfpResult GetTagInfo(DeviceHandle deviceHandle, Span<TagInfo> tagInfo);
        public NfpResult GetRegisterInfo(DeviceHandle deviceHandle, Span<RegisterInfo> registerInfo);
        public NfpResult GetCommonInfo(DeviceHandle deviceHandle, Span<CommonInfo> commonInfo);
        public NfpResult GetModelInfo(DeviceHandle deviceHandle, Span<ModelInfo> modelInfo);
        public NfpResult AttachActivateEvent(DeviceHandle deviceHandle, out int eventHandle);
        public NfpResult AttachDeactivateEvent(DeviceHandle deviceHandle, out int eventHandle);
        public NfpResult GetState(out State state);
        public NfpResult GetDeviceState(DeviceHandle deviceHandle, out NfpDeviceState state);
        public NfpResult GetNpadId(DeviceHandle deviceHandle, out NpadIdType npadId);
        public NfpResult GetApplicationAreaSize(out uint size);
        public NfpResult GetAvailabilityChangeEventHandle(out int eventHandle);
        public NfpResult RecreateApplicationArea(DeviceHandle deviceHandle, uint applicationAreaId, Span<byte> buffer);
        public NfpResult GetRegisterInfoPrivate(DeviceHandle deviceHandle, Span<RegisterInfoPrivate> registerInfoPrivate);
    }
}
