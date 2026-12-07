using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone.Types;
using System;

namespace Ryujinx.Horizon.Services.Psc.Time.Ipc
{
    partial class TimeZoneService : ITimeZoneService
    {
        private readonly TimeZoneManager _timeZoneManager;
        private readonly bool _writePermission;

        public TimeZoneService(TimeZoneManager timeZoneManager, bool writePermission)
        {
            _timeZoneManager = timeZoneManager;
            _writePermission = writePermission;
        }

        [CmifCommand(0)]
        // GetDeviceLocationName() -> nn::time::LocationName
        public TimeResult GetDeviceLocationName(out LocationName locationName)
        {
            locationName = default;
            
            TimeResult result = _timeZoneManager.GetDeviceLocationName(out locationName);

            return result;
        }

        [CmifCommand(1)]
        // SetDeviceLocationName(nn::time::LocationName)
        public TimeResult SetDeviceLocationName(LocationName locationName)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            return TimeResult.NotImplemented;
        }

        [CmifCommand(2)]
        // GetTotalLocationNameCount() -> u32
        public TimeResult GetTotalLocationNameCount(out uint totalLocationNameCount)
        {
            TimeResult result = _timeZoneManager.GetTotalLocationNameCount(out totalLocationNameCount);

            return TimeResult.Success;
        }

        [CmifCommand(3)]
        // LoadLocationNameList(u32 index) -> (u32 outCount, buffer<nn::time::LocationName, 6>)
        public TimeResult LoadLocationNameList(uint index, out uint count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<LocationName> locationNames)
        {
            count = 0;
            
            return TimeResult.NotImplemented;
        }

        [CmifCommand(4)]
        // LoadTimeZoneRule(nn::time::LocationName locationName) -> buffer<nn::time::TimeZoneRule, 0x16>
        public TimeResult LoadTimeZoneRule(LocationName locationName, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules)
        {
            return TimeResult.NotImplemented;
        }

        [CmifCommand(5)] // 2.0.0+
        // GetTimeZoneRuleVersion() -> nn::time::TimeZoneRuleVersion
        public TimeResult GetTimeZoneRuleVersion(out UInt128 timeZoneRuleVersion)
        {
            TimeResult result = _timeZoneManager.GetTimeZoneRuleVersion(out timeZoneRuleVersion);

            return result;
        }

        [CmifCommand(6)] // 5.0.0+
        // GetDeviceLocationNameAndUpdatedTime() -> (nn::time::LocationName, nn::time::SteadyClockTimePoint)
        public TimeResult GetDeviceLocationNameAndUpdatedTime(out LocationName locationName, out SteadyClockTimePoint timePoint)
        {
            timePoint = default;
            
            TimeResult result = _timeZoneManager.GetDeviceLocationName(out locationName);

            if (result == TimeResult.Success)
            {
                result = _timeZoneManager.GetUpdatedTime(out timePoint);
            }

            return result;
        }

        [CmifCommand(7)] // 9.0.0+
        // SetDeviceLocationNameWithTimeZoneRule(nn::time::LocationName locationName, buffer<nn::time::TimeZoneBinary, 0x21> timeZoneBinary)
        public TimeResult SetDeviceLocationNameWithTimeZoneRule(LocationName locationName, [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> timeZoneBinary)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            TimeResult result;

            result = _timeZoneManager.SetDeviceLocationNameWithTimeZoneRule(locationName, timeZoneBinary);

            return result;
        }

        [CmifCommand(8)] // 9.0.0+
        // ParseTimeZoneBinary(buffer<nn::time::TimeZoneBinary, 0x21> timeZoneBinary) -> buffer<nn::time::TimeZoneRule, 0x16>
        public TimeResult ParseTimeZoneBinary(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> timeZoneBinary, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules)
        {
            return _timeZoneManager.ParseTimeZoneRuleBinary(ref rules[0], timeZoneBinary);
        }

        [CmifCommand(20)] // 9.0.0+
        // GetDeviceLocationNameOperationEventReadableHandle() -> handle<copy>
        public TimeResult GetDeviceLocationNameOperationEventReadableHandle([CopyHandle] out int eventHandle)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(100)]
        // ToCalendarTime(nn::time::PosixTime time, buffer<nn::time::TimeZoneRule, 0x15> rules) -> (nn::time::CalendarTime, nn::time::sf::CalendarAdditionalInfo)
        public TimeResult ToCalendarTime(
            long posixTime, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules, 
            out CalendarTime calendarTime, 
            out CalendarAdditionalInfo calendarAdditionalInfo)
        {
            calendarTime = default;
            calendarAdditionalInfo = default;
            
            TimeResult resultCode = _timeZoneManager.ToCalendarTime(in rules[0], posixTime, out CalendarInfo calendar);

            if (resultCode == TimeResult.Success)
            {
                calendarTime = calendar.Time;
                calendarAdditionalInfo = calendar.AdditionalInfo;
            }

            return resultCode;
        }

        [CmifCommand(101)]
        // ToCalendarTimeWithMyRule(nn::time::PosixTime) -> (nn::time::CalendarTime, nn::time::sf::CalendarAdditionalInfo)
        public TimeResult ToCalendarTimeWithMyRule(long posixTime, out CalendarTime calendarTime, out CalendarAdditionalInfo calendarAdditionalInfo)
        {
            calendarTime = default;
            calendarAdditionalInfo = default;
            
            TimeResult resultCode = _timeZoneManager.ToCalendarTimeWithMyRules(posixTime, out CalendarInfo calendar);

            if (resultCode == TimeResult.Success)
            {
                calendarTime = calendar.Time;
                calendarAdditionalInfo = calendar.AdditionalInfo;
            }

            return resultCode;
        }

        [CmifCommand(201)]
        // ToPosixTime(nn::time::CalendarTime calendarTime, buffer<nn::time::TimeZoneRule, 0x15> rules) -> (u32 outCount, buffer<nn::time::PosixTime, 0xa>)
        public TimeResult ToPosixTime(
            CalendarTime calendarTime, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules, 
            out uint count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<long> posixTimes)
        {
            count = 0;
            
            TimeResult resultCode = _timeZoneManager.ToPosixTime(in rules[0], calendarTime, out long posixTime);

            if (resultCode == TimeResult.Success)
            {
                posixTimes[0] = posixTime;
                count = 1;
            }

            return resultCode;
        }

        [CmifCommand(202)]
        // ToPosixTimeWithMyRule(nn::time::CalendarTime calendarTime) -> (u32 outCount, buffer<nn::time::PosixTime, 0xa>)
        public TimeResult ToPosixTimeWithMyRule(
            CalendarTime calendarTime,
            out uint count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<long> posixTimes)
        {
            count = 0;
            
            TimeResult resultCode = _timeZoneManager.ToPosixTimeWithMyRules(calendarTime, out long posixTime);

            if (resultCode == TimeResult.Success)
            {
                posixTimes[0] = posixTime;
                count = 1;
            }

            return resultCode;
        }
    }
}
