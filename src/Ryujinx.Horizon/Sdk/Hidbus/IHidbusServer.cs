using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Hidbus.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Hidbus
{
    interface IHidbusServer : IServiceObject
    {
        public HidbusResult GetBusHandle(
            NpadIdType npadIdType,
            BusType busType,
            AppletResourceUserId appletResourceUserId,
            out bool hasHandle,
            out BusHandle busHandle);
    }
}
