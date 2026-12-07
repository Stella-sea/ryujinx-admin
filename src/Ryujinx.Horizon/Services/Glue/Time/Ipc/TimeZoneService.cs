using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone.Types;
using System;

namespace Ryujinx.Horizon.Services.Glue.Time.Ipc
{
    partial class TimeZoneService : ITimeZoneService
    {
        private readonly TimeZoneContentManager _timeZoneContentManager;
        private readonly Psc.Time.Ipc.TimeZoneService _inner;
        private readonly bool _writePermission;

        public TimeZoneService(TimeZoneContentManager timeZoneContentManager, bool writePermission)
        {
            _timeZoneContentManager = timeZoneContentManager;
            _writePermission = writePermission;
            _inner = new Psc.Time.Ipc.TimeZoneService(timeZoneContentManager.Manager, writePermission);
        }

        [CmifCommand(0)]
        // GetDeviceLocationName() -> nn::time::LocationName
        public TimeResult GetDeviceLocationName(out LocationName locationName)
        {
            return _inner.GetDeviceLocationName(out locationName);
        }

        [CmifCommand(1)]
        // SetDeviceLocationName(nn::time::LocationName)
        public TimeResult SetDeviceLocationName(LocationName locationName)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            return _timeZoneContentManager.SetDeviceLocationName(locationName);
        }

        [CmifCommand(2)]
        // GetTotalLocationNameCount() -> u32
        public TimeResult GetTotalLocationNameCount(out uint totalLocationNameCount)
        {
            return _inner.GetTotalLocationNameCount(out totalLocationNameCount);
        }

        [CmifCommand(3)]
        // LoadLocationNameList(u32 index) -> (u32 outCount, buffer<nn::time::LocationName, 6>)
        public TimeResult LoadLocationNameList(uint index, out uint count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<LocationName> locationNames)
        {
            count = 0;
            
            TimeResult errorCode = _timeZoneContentManager.LoadLocationNameList(index, out string[] locationNameArray, locationNames.Length);

            if (errorCode == TimeResult.Success)
            {
                for (int i = 0; i < locationNameArray.Length; i++)
                {
                    string locationName = locationNameArray[i];
                    int padding = 0x24 - locationName.Length;

                    if (padding < 0)
                    {
                        return TimeResult.LocationNameTooLong;
                    }

                    locationNames[i] = new LocationName(locationName);
                }
            }

            return errorCode;
        }

        [CmifCommand(4)]
        // LoadTimeZoneRule(nn::time::LocationName locationName) -> buffer<nn::time::TimeZoneRule, 0x16>
        public TimeResult LoadTimeZoneRule(LocationName locationName, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules)
        {
            return _timeZoneContentManager.LoadTimeZoneRule(ref rules[0], locationName);
        }

        [CmifCommand(5)] // 2.0.0+
        // GetTimeZoneRuleVersion() -> nn::time::TimeZoneRuleVersion
        public TimeResult GetTimeZoneRuleVersion(out UInt128 timeZoneRuleVersion)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(6)] // 5.0.0+
        // GetDeviceLocationNameAndUpdatedTime() -> (nn::time::LocationName, nn::time::SteadyClockTimePoint)
        public TimeResult GetDeviceLocationNameAndUpdatedTime(out LocationName locationName, out SteadyClockTimePoint timePoint)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(7)] // 9.0.0+
        // SetDeviceLocationNameWithTimeZoneRule(nn::time::LocationName locationName, buffer<nn::time::TimeZoneBinary, 0x21> timeZoneBinary)
        public TimeResult SetDeviceLocationNameWithTimeZoneRule(LocationName locationName, [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> timeZoneBinary)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(8)] // 9.0.0+
        // ParseTimeZoneBinary(buffer<nn::time::TimeZoneBinary, 0x21> timeZoneBinary) -> buffer<nn::time::TimeZoneRule, 0x16>
        public TimeResult ParseTimeZoneBinary(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> timeZoneBinary, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules)
        {
            throw new NotImplementedException();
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
            return _inner.ToCalendarTime(posixTime, rules, out calendarTime, out calendarAdditionalInfo);
        }

        [CmifCommand(101)]
        // ToCalendarTimeWithMyRule(nn::time::PosixTime) -> (nn::time::CalendarTime, nn::time::sf::CalendarAdditionalInfo)
        public TimeResult ToCalendarTimeWithMyRule(long posixTime, out CalendarTime calendarTime, out CalendarAdditionalInfo calendarAdditionalInfo)
        {
            return _inner.ToCalendarTimeWithMyRule(posixTime, out calendarTime, out calendarAdditionalInfo);
        }

        [CmifCommand(201)]
        // ToPosixTime(nn::time::CalendarTime calendarTime, buffer<nn::time::TimeZoneRule, 0x15> rules) -> (u32 outCount, buffer<nn::time::PosixTime, 0xa>)
        public TimeResult ToPosixTime(
            CalendarTime calendarTime, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x4000)] Span<TimeZoneRule> rules, 
            out uint count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<long> posixTimes)
        {
            return _inner.ToPosixTime(calendarTime, rules, out count, posixTimes);
        }

        [CmifCommand(202)]
        // ToPosixTimeWithMyRule(nn::time::CalendarTime calendarTime) -> (u32 outCount, buffer<nn::time::PosixTime, 0xa>)
        public TimeResult ToPosixTimeWithMyRule(
            CalendarTime calendarTime,
            out uint count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<long> posixTimes)
        {
            return _inner.ToPosixTimeWithMyRule(calendarTime, out count, posixTimes);
        }
    }
}
