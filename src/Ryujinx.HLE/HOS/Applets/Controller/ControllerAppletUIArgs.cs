using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using System.Collections.Generic;

namespace Ryujinx.HLE.HOS.Applets.Controller
{
    public struct ControllerAppletUIArgs
    {
        public int PlayerCountMin;
        public int PlayerCountMax;
        public NpadStyleTag SupportedStyles;
        public IEnumerable<PlayerIndex> SupportedPlayers;
        public bool IsDocked;
    }
}
