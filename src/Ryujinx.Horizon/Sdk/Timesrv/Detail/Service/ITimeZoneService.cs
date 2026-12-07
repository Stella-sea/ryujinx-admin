using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv.Detail.Service
{
    interface ITimeZoneService : IServiceObject
    {
        public TimeResult GetDeviceLocationName(out LocationName locationName);
        public TimeResult SetDeviceLocationName(LocationName locationName);
        public TimeResult GetTotalLocationNameCount(out uint totalLocationNameCount);
        public TimeResult LoadLocationNameList(uint index, out uint count, Span<LocationName> locationNames);
        public TimeResult LoadTimeZoneRule(LocationName locationName, Span<TimeZoneRule> rules);
        public TimeResult GetTimeZoneRuleVersion(out UInt128 timeZoneRuleVersion);
        public TimeResult GetDeviceLocationNameAndUpdatedTime(out LocationName locationName, out SteadyClockTimePoint timePoint);
        public TimeResult SetDeviceLocationNameWithTimeZoneRule(LocationName locationName, Span<byte> timeZoneBinaryList);
        public TimeResult ParseTimeZoneBinary(Span<byte> timeZoneBinary, Span<TimeZoneRule> rules);
        public TimeResult GetDeviceLocationNameOperationEventReadableHandle(out int eventHandle);
        public TimeResult ToCalendarTime(long posixTime, Span<TimeZoneRule> rules, out CalendarTime calendarTime, out CalendarAdditionalInfo calendarAdditionalInfo);
        public TimeResult ToCalendarTimeWithMyRule(long posixTime, out CalendarTime calendarTime, out CalendarAdditionalInfo calendarAdditionalInfo);
        public TimeResult ToPosixTime(
            CalendarTime calendarTime, 
            Span<TimeZoneRule> rules, 
            out uint count,
            Span<long> posixTimes);

        public TimeResult ToPosixTimeWithMyRule(
            CalendarTime calendarTime,
            out uint count,
            Span<long> posixTimes);
    }
}
