using Ryujinx.Horizon.Sdk.Btm;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Btm.Ipc
{
    partial class BtmUser : IBtmUser
    {
        [CmifCommand(0)] // 5.0.0+
        // GetCore() -> object<nn::btm::IBtmUserCore>
        public BtmResult GetCore(out IBtmUserCore core)
        {
            core = new BtmUserCore();

            return BtmResult.Success;
        }
    }
}
