using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using Ryujinx.Horizon.Services.Account;
using System;
using System.Buffers.Binary;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Ryujinx.Horizon.Services.Nfc
{
    internal class NfpImpl : IDisposable
    {
        #pragma warning disable IDE0052 // Remove unread private member
        private AppletResourceUserId _appletResourceUserId;
        private ulong _pid;
#pragma warning restore IDE0052
        private RequiredMcuVersionData _mcuData;

        private State _state = State.NonInitialized;

        private SystemEventType _availabilityChangeEvent;

        private CancellationTokenSource _cancelTokenSource;

        private readonly NfpPermissionLevel _permissionLevel;

        public NfpImpl(NfpPermissionLevel permissionLevel)
        {
            _permissionLevel = permissionLevel;
        }

        public NfpResult Initialize(
            AppletResourceUserId uid,
            ulong pid,
            ulong pidPlaceholder,
            Span<RequiredMcuVersionData> requiredMcuVersionData)
        {
            _appletResourceUserId = uid;
            _pid = pid;
            _mcuData = requiredMcuVersionData[0];
            
            // TODO: The mcuData buffer seems to contains entries with a size of 0x40 bytes each. Usage of the data needs to be determined.

            // TODO: Handle this in a controller class directly.
            //       Every functions which use the Handle call nn::hid::system::GetXcdHandleForNpadWithNfc().
            NfcDevice devicePlayer1 = new()
            {
                NpadIdType = NpadIdType.Player1,
                Handle = new DeviceHandle((ulong)HidUtils.GetIndexFromNpadIdType(NpadIdType.Player1)),
                State = NfpDeviceState.Initialized,
            };

            NfcService.NfcDevices.Add(devicePlayer1);

            // TODO: It mounts 0x8000000000000020 save data and stores a random generate value inside. Usage of the data needs to be determined.

            _state = State.Initialized;

            return NfpResult.Success;
        }

        public NfpResult Finalize()
        {
            if (_state == State.Initialized)
            {
                _cancelTokenSource?.Cancel();
                // NOTE: All events are destroyed here.
                NfcService.NfcDevices.Clear();

                _state = State.NonInitialized;
            }

            return NfpResult.Success;
        }

        public NfpResult ListDevices(out int count, Span<DeviceHandle> buffer)
        {
            count = 0;
            
            count = NfcService.NfcDevices.Count;

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                buffer[i] = NfcService.NfcDevices[i].Handle;
            }

            return NfpResult.Success;
        }

        public NfpResult StartDetection(DeviceHandle deviceHandle)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    NfcService.NfcDevices[i].State = NfpDeviceState.SearchingForTag;

                    break;
                }
            }

            KProcess process = Horizon.GetCurrentProcess();

            _cancelTokenSource = new CancellationTokenSource();
            Task.Run(() =>
            {
                Horizon.CurrentProcessBackup = process;
                
                while (true)
                {
                    if (_cancelTokenSource.Token.IsCancellationRequested)
                    {
                        break;
                    }

                    for (int i = 0; i < NfcService.NfcDevices.Count; i++)
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagFound)
                        {
                            NfcService.NfcDevices[i].SignalActivate();
                            Thread.Sleep(125); // NOTE: Simulate amiibo scanning delay.
                            NfcService.NfcDevices[i].SignalDeactivate();

                            break;
                        }
                    }
                }
            }, _cancelTokenSource.Token);

            return NfpResult.Success;
        }

        public NfpResult StopDetection(DeviceHandle deviceHandle)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            _cancelTokenSource?.Cancel();

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    NfcService.NfcDevices[i].State = NfpDeviceState.Initialized;

                    break;
                }
            }

            return NfpResult.Success;
        }

        public NfpResult Mount(DeviceHandle deviceHandle, DeviceType deviceType, MountTarget mountTarget)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (deviceType != 0)
            {
                return NfpResult.WrongArgument;
            }

            if (((uint)mountTarget & 3) == 0)
            {
                return NfpResult.WrongArgument;
            }

            // TODO: Found how the MountTarget is handled.
            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagFound)
                        {
                            // NOTE: This mount the amiibo data, which isn't needed in our case.

                            NfcService.NfcDevices[i].State = NfpDeviceState.TagMounted;

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult Unmount(DeviceHandle deviceHandle)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        // NOTE: This mount the amiibo data, which isn't needed in our case.

                        NfcService.NfcDevices[i].State = NfpDeviceState.TagFound;

                        resultCode = NfpResult.Success;
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult OpenApplicationArea(DeviceHandle deviceHandle, uint applicationAreaId)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            bool isOpened = false;

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            isOpened = VirtualAmiibo.OpenApplicationArea(NfcService.NfcDevices[i].AmiiboId, applicationAreaId);

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            if (!isOpened)
            {
                resultCode = NfpResult.ApplicationAreaIsNull;
            }

            return resultCode;
        }

        public NfpResult GetApplicationArea(DeviceHandle deviceHandle, out uint size, Span<byte> buffer)
        {
            size = 0;
            
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            byte[] applicationArea = VirtualAmiibo.GetApplicationArea(NfcService.NfcDevices[i].AmiiboId);

                            applicationArea.AsSpan().CopyTo(buffer);

                            size = (uint)applicationArea.Length;

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }
                }
            }

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (size == 0)
            {
                return NfpResult.ApplicationAreaIsNull;
            }

            return NfpResult.Success;
        }

        public NfpResult SetApplicationArea(DeviceHandle deviceHandle, Span<byte> buffer)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            VirtualAmiibo.SetApplicationArea(NfcService.NfcDevices[i].AmiiboId, buffer);

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult Flush(DeviceHandle deviceHandle)
        {
            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            // NOTE: Since we handle amiibo through VirtualAmiibo, we don't have to flush anything in our case.
            return NfpResult.Success;
        }

        public NfpResult Restore(DeviceHandle deviceHandle)
        {
            throw new NotImplementedException();
        }

        public NfpResult CreateApplicationArea(
            DeviceHandle deviceHandle, 
            uint applicationAreaId, 
            Span<byte> buffer)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            bool isCreated = false;

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            isCreated = VirtualAmiibo.CreateApplicationArea(NfcService.NfcDevices[i].AmiiboId, applicationAreaId, buffer);

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            if (!isCreated)
            {
                resultCode = NfpResult.ApplicationAreaIsNull;
            }

            return resultCode;
        }

        public NfpResult GetTagInfo(
            DeviceHandle deviceHandle, 
            Span<TagInfo> tagInfo)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State is NfpDeviceState.TagMounted or NfpDeviceState.TagFound)
                        {
                            byte[] uuid = VirtualAmiibo.GenerateUuid(NfcService.NfcDevices[i].AmiiboId, NfcService.NfcDevices[i].UseRandomUuid);

                            if (uuid.Length > AmiiboConstants.UuidMaxLength)
                            {
                                throw new InvalidOperationException($"{nameof(uuid)} is too long: {uuid.Length}");
                            }

                            tagInfo[0] = new()
                            {
                                UuidLength = (byte)uuid.Length,
                                Reserved1 = new Array21<byte>(),
                                Protocol = uint.MaxValue, // All Protocol
                                TagType = uint.MaxValue, // All Type
                                Reserved2 = new Array6<byte>(),
                            };

                            uuid.CopyTo(tagInfo[0].Uuid.AsSpan());

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult GetRegisterInfo(
            DeviceHandle deviceHandle, 
            Span<RegisterInfo> registerInfo)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            registerInfo[0] = VirtualAmiibo.GetRegisterInfo(
                                NfcService.NfcDevices[i].AmiiboId,
                                AccountService.AccountManager.LastOpenedUser.Name);

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult GetCommonInfo(
            DeviceHandle deviceHandle, 
            Span<CommonInfo> commonInfo)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            commonInfo[0] = VirtualAmiibo.GetCommonInfo(NfcService.NfcDevices[i].AmiiboId);

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult GetModelInfo(
            DeviceHandle deviceHandle, 
            Span<ModelInfo> modelInfo)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            modelInfo[0] = new()
                            {
                                Reserved = new Array57<byte>(),
                                CharacterId = BinaryPrimitives.ReverseEndianness(ushort.Parse(NfcService.NfcDevices[i].AmiiboId.AsSpan(0, 4), NumberStyles.HexNumber)),
                                CharacterVariant = byte.Parse(NfcService.NfcDevices[i].AmiiboId.AsSpan(4, 2), NumberStyles.HexNumber),
                                Series = byte.Parse(NfcService.NfcDevices[i].AmiiboId.AsSpan(12, 2), NumberStyles.HexNumber),
                                ModelNumber = ushort.Parse(NfcService.NfcDevices[i].AmiiboId.AsSpan(8, 4), NumberStyles.HexNumber),
                                Type = byte.Parse(NfcService.NfcDevices[i].AmiiboId.AsSpan(6, 2), NumberStyles.HexNumber),
                            };

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        public NfpResult GetActivateEventHandle(DeviceHandle deviceHandle, out int eventHandle)
        {
            eventHandle = 0;
            
            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    Os.CreateSystemEvent(
                        out NfcService.NfcDevices[i].ActivateEvent, 
                        EventClearMode.AutoClear,
                        interProcess: true).AbortOnFailure();

                    eventHandle = Os.GetReadableHandleOfSystemEvent(ref NfcService.NfcDevices[i].ActivateEvent);

                    return NfpResult.Success;
                }
            }

            return NfpResult.DeviceNotFound;
        }

        public NfpResult GetDeactivateEventHandle(DeviceHandle deviceHandle, out int eventHandle)
        {
            eventHandle = 0;
            
            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    Os.CreateSystemEvent(
                        out NfcService.NfcDevices[i].DeactivateEvent, 
                        EventClearMode.AutoClear,
                        interProcess: true).AbortOnFailure();

                    eventHandle = Os.GetReadableHandleOfSystemEvent(ref NfcService.NfcDevices[i].DeactivateEvent);

                    return NfpResult.Success;
                }
            }

            return NfpResult.DeviceNotFound;
        }

        public NfpResult GetState(out State state)
        {
            state = _state;

            return NfpResult.Success;
        }

        public NfpResult GetDeviceState(DeviceHandle deviceHandle, out NfpDeviceState state)
        {
            state = NfpDeviceState.Unavailable;
            
            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State > NfpDeviceState.Unavailable)
                    {
                        throw new InvalidOperationException($"{nameof(NfcService.NfcDevices)} contains an invalid state for device {i}: {NfcService.NfcDevices[i].State}");
                    }

                    state = NfcService.NfcDevices[i].State;

                    return NfpResult.Success;
                }
            }

            return NfpResult.DeviceNotFound;
        }

        public NfpResult GetNpadId(DeviceHandle deviceHandle, out NpadIdType npadId)
        {
            npadId = default;
            
            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    npadId = HidUtils.GetNpadIdTypeFromIndex((PlayerIndex)NfcService.NfcDevices[i].Handle.Handle);

                    return NfpResult.Success;
                }
            }

            return NfpResult.DeviceNotFound;
        }

        public NfpResult GetApplicationAreaSize(out uint size)
        {
            size = AmiiboConstants.ApplicationAreaSize;

            return NfpResult.Success;
        }
        
        public NfpResult GetAvailabilityChangeEventHandle(out int eventHandle)
        {
            Os.CreateSystemEvent(out _availabilityChangeEvent, EventClearMode.AutoClear, interProcess: true).AbortOnFailure();

            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _availabilityChangeEvent);

            return NfpResult.Success;
        }
        
        public NfpResult RecreateApplicationArea(
            DeviceHandle deviceHandle, 
            uint applicationAreaId, 
            Span<byte> buffer)
        {
            throw new NotImplementedException();
        }
        
        public NfpResult GetRegisterInfoPrivate(
            DeviceHandle deviceHandle, 
            Span<RegisterInfoPrivate> registerInfoPrivate)
        {
            NfpResult resultCode = CheckNfcIsEnabled();

            if (resultCode != NfpResult.Success)
            {
                return resultCode;
            }

            if (NfcService.NfcDevices.Count == 0)
            {
                return NfpResult.DeviceNotFound;
            }

            for (int i = 0; i < NfcService.NfcDevices.Count; i++)
            {
                if (NfcService.NfcDevices[i].Handle.Equals(deviceHandle))
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagRemoved)
                    {
                        resultCode = NfpResult.TagNotFound;
                    }
                    else
                    {
                        if (NfcService.NfcDevices[i].State == NfpDeviceState.TagMounted)
                        {
                            registerInfoPrivate[0] = VirtualAmiibo.GetRegisterInfoPrivate(
                                NfcService.NfcDevices[i].AmiiboId,
                                AccountService.AccountManager.LastOpenedUser.Name);

                            resultCode = NfpResult.Success;
                        }
                        else
                        {
                            resultCode = NfpResult.WrongDeviceState;
                        }
                    }

                    break;
                }
            }

            return resultCode;
        }

        private NfpResult CheckNfcIsEnabled()
        {
            // TODO: Call nn::settings::detail::GetNfcEnableFlag when it will be implemented.
            return true ? NfpResult.Success : NfpResult.NfcDisabled;
        }
        
        public void Dispose()
        {
            Os.DestroySystemEvent(ref _availabilityChangeEvent);
        }
    }
}
