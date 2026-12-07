using Ryujinx.Common.Logging;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Xcd.Types;
using Ryujinx.Horizon.Services.AppletManager;
using Ryujinx.Horizon.Services.Nfc;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.HLE.HOS.Applets.Cabinet
{
    internal unsafe class CabinetApplet : IApplet
    {
        private AppletSession _normalSession;

        public event EventHandler AppletStateChanged;

        public Result Start(AppletSession normalSession, AppletSession interactiveSession)
        {
            _normalSession = normalSession;

            byte[] launchParams = _normalSession.Pop();
            byte[] startParamBytes = _normalSession.Pop();

            StartParamForAmiiboSettings startParam = IApplet.ReadStruct<StartParamForAmiiboSettings>(startParamBytes);

            Logger.Stub?.PrintStub(LogClass.ServiceAm, $"CabinetApplet Start Type: {startParam.Type}");

            switch (startParam.Type)
            {
                case 0:
                    StartNicknameAndOwnerSettings(ref startParam);
                    break;
                case 1:
                case 3:
                    StartFormatter(ref startParam);
                    break;
                default:
                    Logger.Error?.Print(LogClass.ServiceAm, $"Unknown AmiiboSettings type: {startParam.Type}");
                    break;
            }

            // Prepare the response
            ReturnValueForAmiiboSettings returnValue = new()
            {
                AmiiboSettingsReturnFlag = (byte)AmiiboSettingsReturnFlag.HasRegisterInfo,
                DeviceHandle = new DeviceHandle
                {
                    Handle = 0 // Dummy device handle
                },
                RegisterInfo = startParam.RegisterInfo
            };

            // Push the response
            _normalSession.Push(BuildResponse(returnValue));
            AppletStateChanged?.Invoke(this, null);

            AmService.AppletManager.ReturnFocus();

            return Result.Success;
        }

        public Result GetResult()
        {
            NfcService.NfcDevices.RemoveAt(0);
            return Result.Success;
        }

        private static void StartFormatter(ref StartParamForAmiiboSettings startParam)
        {
            // Initialize RegisterInfo
            startParam.RegisterInfo = new RegisterInfo();
        }

        private void StartNicknameAndOwnerSettings(ref StartParamForAmiiboSettings startParam)
        {
            Switch.Current.UIHandler.DisplayCabinetDialog(out string newName);
            byte[] nameBytes = Encoding.UTF8.GetBytes(newName);
            Array41<byte> nickName = new();
            nameBytes.CopyTo(nickName.AsSpan());
            startParam.RegisterInfo.Nickname = nickName;
            NfcDevice devicePlayer1 = new()
            {
                NpadIdType = NpadIdType.Player1,
                Handle = new DeviceHandle((ulong)HidUtils.GetIndexFromNpadIdType(NpadIdType.Player1)),
                State = NfpDeviceState.SearchingForTag,
            };
            NfcService.NfcDevices.Add(devicePlayer1);
            Switch.Current.UIHandler.DisplayCabinetMessageDialog();
            string amiiboId = string.Empty;
            bool scanned = false;
            while (!scanned)
            {
                for (int i = 0; i < NfcService.NfcDevices.Count; i++)
                {
                    if (NfcService.NfcDevices[i].State == NfpDeviceState.TagFound)
                    {
                        amiiboId = NfcService.NfcDevices[i].AmiiboId;
                        scanned = true;
                    }
                }
            }

            VirtualAmiibo.UpdateNickName(amiiboId, newName);
        }

        private static byte[] BuildResponse(ReturnValueForAmiiboSettings returnValue)
        {
            int size = Unsafe.SizeOf<ReturnValueForAmiiboSettings>();
            byte[] bytes = new byte[size];

            fixed (byte* bytesPtr = bytes)
            {
                Unsafe.Write(bytesPtr, returnValue);
            }

            return bytes;
        }

        #region Structs

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public unsafe struct TagInfo
        {
            public fixed byte Data[0x58];
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public unsafe struct StartParamForAmiiboSettings
        {
            public byte ZeroValue; // Left at zero by sdknso
            public byte Type;
            public byte Flags;
            public byte AmiiboSettingsStartParamOffset28;
            public ulong AmiiboSettingsStartParam0;

            public TagInfo TagInfo; // Only enabled when flags bit 1 is set
            public RegisterInfo RegisterInfo; // Only enabled when flags bit 2 is set

            public fixed byte StartParamExtraData[0x20];

            public fixed byte Reserved[0x24];
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public unsafe struct ReturnValueForAmiiboSettings
        {
            public byte AmiiboSettingsReturnFlag;
            private readonly byte Padding1;
            private readonly byte Padding2;
            private readonly byte Padding3;
            public DeviceHandle DeviceHandle;
            public TagInfo TagInfo;
            public RegisterInfo RegisterInfo;
            public fixed byte IgnoredBySdknso[0x24];
        }

        public enum AmiiboSettingsReturnFlag : byte
        {
            Cancel = 0,
            HasTagInfo = 2,
            HasRegisterInfo = 4,
            HasTagInfoAndRegisterInfo = 6
        }

        #endregion
    }
}
