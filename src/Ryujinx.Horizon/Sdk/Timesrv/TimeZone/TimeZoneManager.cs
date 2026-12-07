using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone.Types;
using System;
using System.Threading;

namespace Ryujinx.Horizon.Sdk.Timesrv.TimeZone
{
    class TimeZoneManager
    {
        private bool _isInitialized;
        private Box<TimeZoneRule> _myRules;
        private string _deviceLocationName;
        private UInt128 _timeZoneRuleVersion;
        private uint _totalLocationNameCount;
        private SteadyClockTimePoint _timeZoneUpdateTimePoint;
        private readonly Lock _lock = new();

        public TimeZoneManager()
        {
            _isInitialized = false;
            _deviceLocationName = "UTC";
            _timeZoneRuleVersion = new UInt128();
            _myRules = new Box<TimeZoneRule>();

            _timeZoneUpdateTimePoint = SteadyClockTimePoint.GetRandom();
        }

        public bool IsInitialized()
        {
            bool res;

            lock (_lock)
            {
                res = _isInitialized;
            }

            return res;
        }

        public void MarkInitialized()
        {
            lock (_lock)
            {
                _isInitialized = true;
            }
        }

        public TimeResult GetDeviceLocationName(out LocationName deviceLocationName)
        {
            TimeResult result = TimeResult.UninitializedClock;

            deviceLocationName = default;

            lock (_lock)
            {
                if (_isInitialized)
                {
                    deviceLocationName = new LocationName(_deviceLocationName);
                    result = TimeResult.Success;
                }
            }

            return result;
        }

        public TimeResult SetDeviceLocationNameWithTimeZoneRule(LocationName deviceLocationName, Span<byte> timeZoneBinarySpan)
        {
            TimeResult result = TimeResult.TimeZoneConversionFailed;

            lock (_lock)
            {
                Box<TimeZoneRule> rules = new();

                bool timeZoneConversionSuccess = TimeZone.ParseTimeZoneBinary(ref rules.Data, timeZoneBinarySpan);

                if (timeZoneConversionSuccess)
                {
                    _deviceLocationName = deviceLocationName.GetNameString();
                    _myRules = rules;
                    result = TimeResult.Success;
                }
            }

            return result;
        }

        public void SetTotalLocationNameCount(uint totalLocationNameCount)
        {
            lock (_lock)
            {
                _totalLocationNameCount = totalLocationNameCount;
            }
        }

        public TimeResult GetTotalLocationNameCount(out uint totalLocationNameCount)
        {
            TimeResult result = TimeResult.UninitializedClock;

            totalLocationNameCount = 0;

            lock (_lock)
            {
                if (_isInitialized)
                {
                    totalLocationNameCount = _totalLocationNameCount;
                    result = TimeResult.Success;
                }
            }

            return result;
        }

        public TimeResult SetUpdatedTime(SteadyClockTimePoint timeZoneUpdatedTimePoint, bool bypassUninitialized = false)
        {
            TimeResult result = TimeResult.UninitializedClock;

            lock (_lock)
            {
                if (_isInitialized || bypassUninitialized)
                {
                    _timeZoneUpdateTimePoint = timeZoneUpdatedTimePoint;
                    result = TimeResult.Success;
                }
            }

            return result;
        }

        public TimeResult GetUpdatedTime(out SteadyClockTimePoint timeZoneUpdatedTimePoint)
        {
            TimeResult result;

            lock (_lock)
            {
                if (_isInitialized)
                {
                    timeZoneUpdatedTimePoint = _timeZoneUpdateTimePoint;
                    result = TimeResult.Success;
                }
                else
                {
                    timeZoneUpdatedTimePoint = SteadyClockTimePoint.GetRandom();
                    result = TimeResult.UninitializedClock;
                }
            }

            return result;
        }

        public TimeResult ParseTimeZoneRuleBinary(ref TimeZoneRule outRules, Span<byte> timeZoneBinarySpan)
        {
            TimeResult result = TimeResult.Success;

            lock (_lock)
            {
                bool timeZoneConversionSuccess = TimeZone.ParseTimeZoneBinary(ref outRules, timeZoneBinarySpan);

                if (!timeZoneConversionSuccess)
                {
                    result = TimeResult.TimeZoneConversionFailed;
                }
            }

            return result;
        }

        public void SetTimeZoneRuleVersion(UInt128 timeZoneRuleVersion)
        {
            lock (_lock)
            {
                _timeZoneRuleVersion = timeZoneRuleVersion;
            }
        }

        public TimeResult GetTimeZoneRuleVersion(out UInt128 timeZoneRuleVersion)
        {
            TimeResult result;

            lock (_lock)
            {
                if (_isInitialized)
                {
                    timeZoneRuleVersion = _timeZoneRuleVersion;
                    result = TimeResult.Success;
                }
                else
                {
                    timeZoneRuleVersion = new UInt128();
                    result = TimeResult.UninitializedClock;
                }
            }

            return result;
        }

        public TimeResult ToCalendarTimeWithMyRules(long time, out CalendarInfo calendar)
        {
            TimeResult result;

            lock (_lock)
            {
                if (_isInitialized)
                {
                    result = ToCalendarTime(in _myRules.Data, time, out calendar);
                }
                else
                {
                    calendar = new CalendarInfo();
                    result = TimeResult.UninitializedClock;
                }
            }

            return result;
        }

        public TimeResult ToCalendarTime(in TimeZoneRule rules, long time, out CalendarInfo calendar)
        {
            TimeResult result;

            lock (_lock)
            {
                result = TimeZone.ToCalendarTime(in rules, time, out calendar);
            }

            return result;
        }

        public TimeResult ToPosixTimeWithMyRules(CalendarTime calendarTime, out long posixTime)
        {
            TimeResult result;

            lock (_lock)
            {
                if (_isInitialized)
                {
                    result = ToPosixTime(in _myRules.Data, calendarTime, out posixTime);
                }
                else
                {
                    posixTime = 0;
                    result = TimeResult.UninitializedClock;
                }
            }

            return result;
        }

        public TimeResult ToPosixTime(in TimeZoneRule rules, CalendarTime calendarTime, out long posixTime)
        {
            TimeResult result;

            lock (_lock)
            {
                result = TimeZone.ToPosixTime(in rules, calendarTime, out posixTime);
            }

            return result;
        }
    }
}
