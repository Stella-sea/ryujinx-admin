using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Hid.Types;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Hid.Hid.Ipc
{
    partial class HidSystemServer : IHidSystemServer
    {
        [CmifCommand(303)]
        // ApplyNpadSystemCommonPolicy(u64)
        public HidResult ApplyNpadSystemCommonPolicy(ulong commonPolicy)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { commonPolicy });

            return HidResult.Success;
        }

        [CmifCommand(306)]
        // GetLastActiveNpad(u32) -> u8, u8
        public HidResult GetLastActiveNpad(out uint lastActiveNpad)
        {
            lastActiveNpad = (uint)HidService.HidImpl.Npads.ActiveCount;

            return HidResult.Success;
        }

        [CmifCommand(307)]
        // GetNpadSystemExtStyle() -> u64
        public HidResult GetNpadSystemExtStyle(out ulong extStyle)
        {
            extStyle = 0;
            
            foreach (PlayerIndex playerIndex in HidService.HidImpl.Npads.GetSupportedPlayers())
            {
                if (HidUtils.GetNpadIdTypeFromIndex(playerIndex) > NpadIdType.Handheld)
                {
                    return HidResult.InvalidNpadIdType;
                }
            }

            extStyle = (ulong)HidService.HidImpl.Npads.SupportedStyleTag;

            return HidResult.Success;
        }

        [CmifCommand(314)] // 9.0.0+
        // GetAppletFooterUiType(u32) -> u8
        public HidResult GetAppletFooterUiType(NpadIdType npadIdType, out AppletFooterUiType appletFooterUiType)
        {
            PlayerIndex playerIndex = HidUtils.GetIndexFromNpadIdType(npadIdType);

            appletFooterUiType = HidService.HidImpl.SharedMemory.Npads[(int)playerIndex].InternalState.AppletFooterUiType;

            return HidResult.Success;
        }
    }
}
