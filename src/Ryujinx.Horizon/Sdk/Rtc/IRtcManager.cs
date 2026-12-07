using Ryujinx.Horizon.Sdk.Pcv;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Rtc
{
    interface IRtcManager : IServiceObject
    {
        public PcvResult GetTimeInSeconds(DeviceCode deviceCode, out ulong rtcValue);
    }
}
