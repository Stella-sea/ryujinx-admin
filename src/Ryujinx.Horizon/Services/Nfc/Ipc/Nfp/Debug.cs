using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using System;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfp
{
    partial class Debug : IDebug, IDisposable
    {
        private readonly NfpImpl _impl;

        public Debug()
        {
            _impl = new NfpImpl(NfpPermissionLevel.Debug);
        }

        [CmifCommand(0)]
        // Initialize(u64, u64, pid, buffer<unknown, 5>)
        public NfpResult Initialize(
            AppletResourceUserId uid,
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<RequiredMcuVersionData> requiredMcuVersionData)
        {
            return _impl.Initialize(uid, pid, pidPlaceholder, requiredMcuVersionData);
        }

        [CmifCommand(1)]
        // Finalize()
        public NfpResult Finalize()
        {
            return _impl.Finalize();
        }

        [CmifCommand(2)]
        // ListDevices() -> (u32, buffer<unknown, 0xa>)
        public NfpResult ListDevices(out int count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<DeviceHandle> buffer)
        {
            return _impl.ListDevices(out count, buffer);
        }

        [CmifCommand(3)]
        // StartDetection(bytes<8, 4>)
        public NfpResult StartDetection(DeviceHandle deviceHandle)
        {
            return _impl.StartDetection(deviceHandle);
        }

        [CmifCommand(4)]
        // StopDetection(bytes<8, 4>)
        public NfpResult StopDetection(DeviceHandle deviceHandle)
        {
            return _impl.StopDetection(deviceHandle);
        }

        [CmifCommand(5)]
        // Mount(bytes<8, 4>, u32, u32)
        public NfpResult Mount(DeviceHandle deviceHandle, DeviceType deviceType, MountTarget mountTarget)
        {
            return _impl.Mount(deviceHandle, deviceType, mountTarget);
        }

        [CmifCommand(6)]
        // Unmount(bytes<8, 4>)
        public NfpResult Unmount(DeviceHandle deviceHandle)
        {
            return _impl.Unmount(deviceHandle);
        }

        [CmifCommand(7)]
        // OpenApplicationArea(bytes<8, 4>, u32)
        public NfpResult OpenApplicationArea(DeviceHandle deviceHandle, uint applicationAreaId)
        {
            return _impl.OpenApplicationArea(deviceHandle, applicationAreaId);
        }

        [CmifCommand(8)]
        // GetApplicationArea(bytes<8, 4>) -> (u32, buffer<unknown, 6>)
        public NfpResult GetApplicationArea(DeviceHandle deviceHandle, out uint size, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return _impl.GetApplicationArea(deviceHandle, out size, buffer);
        }

        [CmifCommand(9)]
        // SetApplicationArea(bytes<8, 4>, buffer<unknown, 5>)
        public NfpResult SetApplicationArea(DeviceHandle deviceHandle, [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return _impl.SetApplicationArea(deviceHandle, buffer);
        }

        [CmifCommand(10)]
        // Flush(bytes<8, 4>)
        public NfpResult Flush(DeviceHandle deviceHandle)
        {
            return _impl.Flush(deviceHandle);
        }

        [CmifCommand(11)]
        // Restore(bytes<8, 4>)
        public NfpResult Restore(DeviceHandle deviceHandle)
        {
            return _impl.Restore(deviceHandle);
        }

        [CmifCommand(12)]
        // CreateApplicationArea(bytes<8, 4>, u32, buffer<unknown, 5>)
        public NfpResult CreateApplicationArea(
            DeviceHandle deviceHandle, 
            uint applicationAreaId, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return _impl.CreateApplicationArea(deviceHandle, applicationAreaId, buffer);
        }

        [CmifCommand(13)]
        // GetTagInfo(bytes<8, 4>) -> buffer<unknown<0x58>, 0x1a>
        public NfpResult GetTagInfo(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x58)] Span<TagInfo> tagInfo)
        {
            return _impl.GetTagInfo(deviceHandle, tagInfo);
        }

        [CmifCommand(14)]
        // GetRegisterInfo(bytes<8, 4>) -> buffer<unknown<0x100>, 0x1a>
        public NfpResult GetRegisterInfo(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x100)] Span<RegisterInfo> registerInfo)
        {
            return _impl.GetRegisterInfo(deviceHandle, registerInfo);
        }

        [CmifCommand(15)]
        // GetCommonInfo(bytes<8, 4>) -> buffer<unknown<0x40>, 0x1a>
        public NfpResult GetCommonInfo(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x40)] Span<CommonInfo> commonInfo)
        {
            return _impl.GetCommonInfo(deviceHandle, commonInfo);
        }

        [CmifCommand(16)]
        // GetModelInfo(bytes<8, 4>) -> buffer<unknown<0x40>, 0x1a>
        public NfpResult GetModelInfo(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x40)] Span<ModelInfo> modelInfo)
        {
            return _impl.GetModelInfo(deviceHandle, modelInfo);
        }

        [CmifCommand(17)]
        // AttachActivateEvent(bytes<8, 4>) -> handle<copy>
        public NfpResult AttachActivateEvent(DeviceHandle deviceHandle, [CopyHandle] out int eventHandle)
        {
            return _impl.GetActivateEventHandle(deviceHandle, out eventHandle);
        }

        [CmifCommand(18)]
        // AttachDeactivateEvent(bytes<8, 4>) -> handle<copy>
        public NfpResult AttachDeactivateEvent(DeviceHandle deviceHandle, [CopyHandle] out int eventHandle)
        {
            return _impl.GetDeactivateEventHandle(deviceHandle, out eventHandle);
        }

        [CmifCommand(19)]
        // GetState() -> u32
        public NfpResult GetState(out State state)
        {
            return _impl.GetState(out state);
        }

        [CmifCommand(20)]
        // GetDeviceState(bytes<8, 4>) -> u32
        public NfpResult GetDeviceState(DeviceHandle deviceHandle, out NfpDeviceState state)
        {
            return _impl.GetDeviceState(deviceHandle, out state);
        }

        [CmifCommand(21)]
        // GetNpadId(bytes<8, 4>) -> u32
        public NfpResult GetNpadId(DeviceHandle deviceHandle, out NpadIdType npadId)
        {
            return _impl.GetNpadId(deviceHandle, out npadId);
        }

        [CmifCommand(22)]
        // GetApplicationAreaSize() -> u32
        public NfpResult GetApplicationAreaSize(out uint size)
        {
            return _impl.GetApplicationAreaSize(out size);
        }

        [CmifCommand(23)] // 3.0.0+
        // AttachAvailabilityChangeEvent() -> handle<copy>
        public NfpResult GetAvailabilityChangeEventHandle([CopyHandle] out int eventHandle)
        {
            return _impl.GetAvailabilityChangeEventHandle(out eventHandle);
        }

        [CmifCommand(24)] // 3.0.0+
        // RecreateApplicationArea(bytes<8, 4>, u32, buffer<unknown, 5>)
        public NfpResult RecreateApplicationArea(
            DeviceHandle deviceHandle, 
            uint applicationAreaId, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return _impl.RecreateApplicationArea(deviceHandle, applicationAreaId, buffer);
        }

        [CmifCommand(102)]
        // GetRegisterInfoPrivate(bytes<8, 4>) -> buffer<unknown<0x100>, 0x1a>
        public NfpResult GetRegisterInfoPrivate(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x100)] Span<RegisterInfoPrivate> registerInfoPrivate)
        {
            return _impl.GetRegisterInfoPrivate(deviceHandle, registerInfoPrivate);
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _impl.Dispose();
            }
        }
        
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
