using Ryujinx.Horizon.Sdk.Pcv;
using Ryujinx.Horizon.Sdk.Rtc;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Pcv.Rtc.Ipc
{
    public partial class RtcManager : IRtcManager
    {
        [CmifCommand(0)]
        // GetTimeInSeconds(DeviceCode device_code) -> u64
        public PcvResult GetTimeInSeconds(DeviceCode deviceCode, out ulong rtcValue)
        {
            return GetExternalRtcValue(out rtcValue);
        }
        
        public static PcvResult GetExternalRtcValue(out ulong rtcValue)
        {
            // TODO: emulate MAX77620/MAX77812 RTC
            rtcValue = (ulong)(DateTime.Now.ToUniversalTime() - DateTime.UnixEpoch).TotalSeconds;

            return PcvResult.Success;
        }
    }
}
