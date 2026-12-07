using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Mifare.Types;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Nfc.Mifare.Detail
{
    interface IUser : IServiceObject
    {
        public MifareResult Initialize(
            AppletResourceUserId uid,
            ulong pid,
            ulong pidPlaceholder,
            Span<RequiredMcuVersionData> requiredMcuVersionData);
        
        public MifareResult Finalize();
        public MifareResult ListDevices(out int count, Span<DeviceHandle> buffer);
        public MifareResult StartDetection(DeviceHandle deviceHandle);
        public MifareResult StopDetection(DeviceHandle deviceHandle);
        public MifareResult ReadMifare(
            DeviceHandle deviceHandle, 
            Span<NfcMifareReadBlockParameter> readBlockParameter, 
            Span<NfcMifareReadBlockData> readBlockData);
        
        public MifareResult WriteMifare(
            DeviceHandle deviceHandle,
            Span<NfcMifareWriteBlockParameter> writeBlockParameter);
        
        public MifareResult GetTagInfo(DeviceHandle deviceHandle, Span<TagInfo> tagInfo);
        public MifareResult GetActivateEventHandle(DeviceHandle deviceHandle, out int eventHandle);
        public MifareResult GetDeactivateEventHandle(DeviceHandle deviceHandle, out int eventHandle);
        public MifareResult GetState(out State state);
        public MifareResult GetDeviceState(DeviceHandle deviceHandle, out NfpDeviceState state);
        public MifareResult GetNpadId(DeviceHandle deviceHandle, out NpadIdType npadId);
        public MifareResult GetAvailabilityChangeEventHandle(out int eventHandle);
    }
}
