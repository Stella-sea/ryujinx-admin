using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv.Detail.Service
{
    interface IStaticService : IServiceObject
    {
        public TimeResult GetStandardUserSystemClock(out ISystemClock systemClock);
        public TimeResult GetStandardNetworkSystemClock(out ISystemClock systemClock);
        public TimeResult GetStandardSteadyClock(out ISteadyClock steadyClock);
        public TimeResult GetTimeZoneService(out ITimeZoneService timeZoneService);
        public TimeResult GetStandardLocalSystemClock(out ISystemClock systemClock);
        public TimeResult GetEphemeralNetworkSystemClock(out ISystemClock systemClock);
        public TimeResult GetSharedMemoryNativeHandle(out int nativeHandle);
        public TimeResult SetStandardSteadyClockInternalOffset(TimeSpanType internalOffset);
        public TimeResult GetStandardSteadyClockRtcValue(out ulong rtcValue);
        public TimeResult IsStandardUserSystemClockAutomaticCorrectionEnabled(out bool isAutomaticCorrectionEnabled);
        public TimeResult SetStandardUserSystemClockAutomaticCorrectionEnabled(bool isAutomaticCorrectionEnabled);
        public TimeResult GetStandardUserSystemClockInitialYear(out uint initialYear);
        public TimeResult IsStandardNetworkSystemClockAccuracySufficient(out bool isAccuracySufficient);
        public TimeResult GetStandardUserSystemClockAutomaticCorrectionUpdatedTime(out SteadyClockTimePoint automaticCorrectionUpdatedTime);
        public TimeResult CalculateMonotonicSystemClockBaseTimePoint(SystemClockContext otherContext, out long baseTimePoint);
        public TimeResult GetClockSnapshot(byte type, Span<ClockSnapshot> clockSnapshot);
        public TimeResult GetClockSnapshotFromSystemClockContext(
            byte type, 
            SystemClockContext userContext, 
            SystemClockContext networkContext,
            Span<ClockSnapshot> clockSnapshot);
        
        public TimeResult CalculateStandardUserSystemClockDifferenceByUser(
            in ClockSnapshot clockSnapshot1, 
            in ClockSnapshot clockSnapshot2, 
            out TimeSpanType timeDifference);
        
        public TimeResult CalculateSpanBetween(
            in ClockSnapshot clockSnapshot1,
            in ClockSnapshot clockSnapshot2,
            out TimeSpanType timeBetween);
    }
}
