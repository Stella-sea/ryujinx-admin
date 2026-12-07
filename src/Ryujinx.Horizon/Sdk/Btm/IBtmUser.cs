using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Btm
{
    interface IBtmUser : IServiceObject
    {
        public BtmResult GetCore(out IBtmUserCore core);
    }
}
