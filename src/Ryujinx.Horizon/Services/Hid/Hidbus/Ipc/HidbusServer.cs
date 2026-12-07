using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Hidbus;
using Ryujinx.Horizon.Sdk.Hidbus.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Hid.Hidbus.Ipc
{
    partial class HidbusServer : IHidbusServer
    {
        [CmifCommand(1)]
        // GetBusHandle(nn::hid::NpadIdType, nn::hidbus::BusType, nn::applet::AppletResourceUserId) -> (bool HasHandle, nn::hidbus::BusHandle)
        public HidbusResult GetBusHandle(
            NpadIdType npadIdType,
            BusType busType,
            AppletResourceUserId appletResourceUserId,
            out bool hasHandle,
            out BusHandle busHandle)
        {
            hasHandle = false;
            busHandle = new BusHandle();

            Logger.Stub?.PrintStub(LogClass.ServiceHid, new { npadIdType, busType, appletResourceUserId });

            return HidbusResult.Success;
        }
    }
}
