using Ryujinx.Horizon.Sdk.Hid.Types;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Hid
{
    interface IHidSystemServer : IServiceObject
    {
        public HidResult ApplyNpadSystemCommonPolicy(ulong commonPolicy);
        public HidResult GetLastActiveNpad(out uint lastActiveNpad);
        public HidResult GetNpadSystemExtStyle(out ulong extStyle);
        public HidResult GetAppletFooterUiType(NpadIdType npadIdType, out AppletFooterUiType appletFooterUiType);
    }
}
