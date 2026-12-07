using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv.Detail.Service
{
    interface ITimeServiceManager : IServiceObject
    {
        public TimeResult GetStaticServiceAsUser(out IStaticService staticService);
        public TimeResult GetStaticServiceAsAdmin(out IStaticService staticService);
        public TimeResult GetStaticServiceAsRepair(out IStaticService staticService);
        public TimeResult GetStaticServiceAsServiceManager(out IStaticService staticService);

        public TimeResult SetupStandardSteadyClock(
            UInt128 clockSourceId,
            TimeSpanType setupValue,
            TimeSpanType internalOffset,
            TimeSpanType testOffset,
            bool isRtcResetDetected);
        
        public TimeResult SetupStandardLocalSystemClock(SystemClockContext clockContext, long posixTime);
        public TimeResult SetupStandardNetworkSystemClock(SystemClockContext clockContext, TimeSpanType sufficientAccuracy);
        public TimeResult SetupStandardUserSystemClock(bool isAutomaticCorrectionEnabled, SteadyClockTimePoint steadyClockTimePoint);

        public TimeResult SetupTimeZoneManager(
            LocationName locationName,
            SteadyClockTimePoint timeZoneUpdateTimePoint,
            uint totalLocationNameCount,
            UInt128 timeZoneRuleVersion,
            Span<byte> timeZoneBinary);
        
        public TimeResult SetupEphemeralNetworkSystemClock();
        public TimeResult GetStandardLocalClockOperationEvent(out int eventHandle);
        public TimeResult GetStandardNetworkClockOperationEventForServiceManager(out int eventHandle);
        public TimeResult GetEphemeralNetworkClockOperationEventForServiceManager(out int eventHandle);
        public TimeResult GetStandardUserSystemClockAutomaticCorrectionEvent(out int eventHandle);
        public TimeResult SetStandardSteadyClockBaseTime(TimeSpanType rtcOffset);
        public TimeResult GetClosestAlarmUpdatedEvent(out int eventHandle);
        public TimeResult CheckAndSignalAlarms();
        public TimeResult GetClosestAlarmInfo();
    }
}
