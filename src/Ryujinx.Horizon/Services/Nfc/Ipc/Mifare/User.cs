using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Mifare;
using Ryujinx.Horizon.Sdk.Nfc.Mifare.Detail;
using Ryujinx.Horizon.Sdk.Nfc.Mifare.Types;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using System;
using System.Threading;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Mifare
{
    partial class User : IUser, IDisposable
    {
        private readonly NfpImpl _impl;

        public User()
        {
            _impl = new NfpImpl(NfpPermissionLevel.User);
        }
        
        [CmifCommand(0)]
        public MifareResult Initialize(
            AppletResourceUserId uid,
            ulong pid,
            ulong pidPlaceholder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<RequiredMcuVersionData> requiredMcuVersionData)
        {
            return (MifareResult)_impl.Initialize(uid, pid, pidPlaceholder, requiredMcuVersionData);
        }

        [CmifCommand(1)]
        public MifareResult Finalize()
        {
            return (MifareResult)_impl.Finalize();
        }

        [CmifCommand(2)]
        public MifareResult ListDevices(out int count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<DeviceHandle> buffer)
        {
            return (MifareResult)_impl.ListDevices(out count, buffer);
        }

        [CmifCommand(3)]
        public MifareResult StartDetection(DeviceHandle deviceHandle)
        {
            return (MifareResult)_impl.StartDetection(deviceHandle);
        }

        [CmifCommand(4)]
        public MifareResult StopDetection(DeviceHandle deviceHandle)
        {
            return (MifareResult)_impl.StopDetection(deviceHandle);
        }

        [CmifCommand(5)]
        public MifareResult ReadMifare(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<NfcMifareReadBlockParameter> readBlockParameter, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<NfcMifareReadBlockData> readBlockData)
        {
            if (NfcService.NfcDevices.Count == 0)
            {
                return MifareResult.DeviceNotFound;
            }

            Thread.Sleep(125 * readBlockParameter.Length); // NOTE: Simulate skylander scanning delay.

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        return MifareResult.TagNotFound;
                    }
                    
                    for (int p = 0; p < readBlockParameter.Length; p++)
                    {
                        NfcMifareReadBlockData blockData = new()
                        {
                            SectorNumber = readBlockParameter[p].SectorNumber,
                            Reserved = new Array7<byte>(),
                        };
                        byte[] data = new byte[16];

                        switch (readBlockParameter[p].SectorKey.MifareCommand)
                        {
                            case NfcMifareCommand.NfcMifareCommand_Read:
                            case NfcMifareCommand.NfcMifareCommand_AuthA:
                                if (IsCurrentBlockKeyBlock(readBlockParameter[p].SectorNumber))
                                {
                                    Array.Copy(NfcService.NfcDevices[i].Data, (16 * readBlockParameter[p].SectorNumber) + 6, data, 6, 4);
                                }
                                else
                                {
                                    Array.Copy(NfcService.NfcDevices[i].Data, 16 * readBlockParameter[p].SectorNumber, data, 0, 16);
                                }
                                data.CopyTo(blockData.Data.AsSpan());
                                readBlockData[p] = blockData;
                                break;
                        }
                    }
                }
            }

            return MifareResult.Success;
        }

        [CmifCommand(6)]
        public MifareResult WriteMifare(
            DeviceHandle deviceHandle,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<NfcMifareWriteBlockParameter> writeBlockParameter)
        {
            if (NfcService.NfcDevices.Count == 0)
            {
                return MifareResult.DeviceNotFound;
            }

            Thread.Sleep(125 * writeBlockParameter.Length); // NOTE: Simulate skylander scanning delay.

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        return MifareResult.TagNotFound;
                    }
                    else
                    {
                        for (int p = 0; p < writeBlockParameter.Length; p++)
                        {
                            switch (writeBlockParameter[p].SectorKey.MifareCommand)
                            {
                                case NfcMifareCommand.NfcMifareCommand_Write:
                                case NfcMifareCommand.NfcMifareCommand_AuthA:
                                    writeBlockParameter[p].Data.AsSpan().CopyTo(NfcService.NfcDevices[i].Data.AsSpan(writeBlockParameter[p].SectorNumber * 16, 16));
                                    break;
                            }
                        }
                    }
                }
            }

            return MifareResult.Success;
        }

        [CmifCommand(7)]
        public MifareResult GetTagInfo(
            DeviceHandle deviceHandle, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x58)] Span<TagInfo> tagInfo)
        {
            return (MifareResult)_impl.GetTagInfo(deviceHandle, tagInfo);
        }

        [CmifCommand(8)]
        public MifareResult GetActivateEventHandle(DeviceHandle deviceHandle, [CopyHandle] out int eventHandle)
        {
            return (MifareResult)_impl.GetActivateEventHandle(deviceHandle, out eventHandle);
        }

        [CmifCommand(9)]
        public MifareResult GetDeactivateEventHandle(DeviceHandle deviceHandle, [CopyHandle] out int eventHandle)
        {
            return (MifareResult)_impl.GetDeactivateEventHandle(deviceHandle, out eventHandle);
        }

        [CmifCommand(10)]
        public MifareResult GetState(out State state)
        {
            return (MifareResult)_impl.GetState(out state);
        }

        [CmifCommand(11)]
        public MifareResult GetDeviceState(DeviceHandle deviceHandle, out NfpDeviceState state)
        {
            return (MifareResult)_impl.GetDeviceState(deviceHandle, out state);
        }

        [CmifCommand(12)]
        public MifareResult GetNpadId(DeviceHandle deviceHandle, out NpadIdType npadId)
        {
            return (MifareResult)_impl.GetNpadId(deviceHandle, out npadId);
        }

        [CmifCommand(13)]
        public MifareResult GetAvailabilityChangeEventHandle([CopyHandle] out int eventHandle)
        {
            return (MifareResult)_impl.GetAvailabilityChangeEventHandle(out eventHandle);
        }

        private bool IsCurrentBlockKeyBlock(byte block)
        {
            return ((block + 1) % 4) == 0;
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
