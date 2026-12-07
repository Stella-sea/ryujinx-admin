using Ryujinx.Cpu;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Types;
using System;

namespace Ryujinx.Horizon.Services.Psc.Time.Ipc
{
    partial class StaticService : IStaticService
    {
        private readonly TimePermissions _permissions;

        private int _timeSharedMemoryNativeHandle = 0;

        public StaticService(TimePermissions permissions)
        {
            _permissions = permissions;
        }

        [CmifCommand(0)]
        // GetStandardUserSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetStandardUserSystemClock(out ISystemClock systemClock)
        {
            systemClock = new SystemClock(PscService.TimeManager.StandardUserSystemClock,
                (_permissions & TimePermissions.UserSystemClockWritableMask) != 0,
                (_permissions & TimePermissions.BypassUninitialized) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(1)]
        // GetStandardNetworkSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetStandardNetworkSystemClock(out ISystemClock systemClock)
        {
            systemClock = new SystemClock(PscService.TimeManager.StandardNetworkSystemClock,
                (_permissions & TimePermissions.NetworkSystemClockWritableMask) != 0,
                (_permissions & TimePermissions.BypassUninitialized) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(2)]
        // GetStandardSteadyClock() -> object<nn::timesrv::detail::service::ISteadyClock>
        public TimeResult GetStandardSteadyClock(out ISteadyClock steadyClock)
        {
            steadyClock = new SteadyClock(PscService.TimeManager.StandardSteadyClock,
                (_permissions & TimePermissions.SteadyClockWritableMask) != 0,
                (_permissions & TimePermissions.BypassUninitialized) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(3)]
        // GetTimeZoneService() -> object<nn::timesrv::detail::service::ITimeZoneService>
        public TimeResult GetTimeZoneService(out ITimeZoneService timeZoneService)
        {
            timeZoneService = new TimeZoneService(PscService.TimeManager.TimeZone.Manager,
                (_permissions & TimePermissions.TimeZoneWritableMask) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(4)]
        // GetStandardLocalSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetStandardLocalSystemClock(out ISystemClock systemClock)
        {
            systemClock = new SystemClock(PscService.TimeManager.StandardLocalSystemClock,
                (_permissions & TimePermissions.LocalSystemClockWritableMask) != 0,
                (_permissions & TimePermissions.BypassUninitialized) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(5)] // 4.0.0+
        // GetEphemeralNetworkSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetEphemeralNetworkSystemClock(out ISystemClock systemClock)
        {
            systemClock = new SystemClock(PscService.TimeManager.StandardNetworkSystemClock,
                (_permissions & TimePermissions.NetworkSystemClockWritableMask) != 0,
                (_permissions & TimePermissions.BypassUninitialized) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(20)] // 6.0.0+
        // GetSharedMemoryNativeHandle() -> handle<copy>
        public TimeResult GetSharedMemoryNativeHandle([CopyHandle] out int nativeHandle)
        {
            if (_timeSharedMemoryNativeHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(PscService.TimeManager.SharedMemory.GetSharedMemory(), out _timeSharedMemoryNativeHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            nativeHandle = _timeSharedMemoryNativeHandle;

            return TimeResult.Success;
        }

        [CmifCommand(50)] // 4.0.0+
        // SetStandardSteadyClockInternalOffset(nn::TimeSpanType internal_offset)
        public TimeResult SetStandardSteadyClockInternalOffset(TimeSpanType internalOffset)
        {
            // This is only implemented in glue's StaticService.
            return TimeResult.NotImplemented;
        }

        [CmifCommand(51)] // 9.0.0+
        // GetStandardSteadyClockRtcValue() -> u64
        public TimeResult GetStandardSteadyClockRtcValue(out ulong rtcValue)
        {
            rtcValue = 0;
            
            // This is only implemented in glue's StaticService.
            return TimeResult.NotImplemented;
        }

        [CmifCommand(100)]
        // IsStandardUserSystemClockAutomaticCorrectionEnabled() -> bool
        public TimeResult IsStandardUserSystemClockAutomaticCorrectionEnabled(out bool isAutomaticCorrectionEnabled)
        {
            isAutomaticCorrectionEnabled = false;
            
            StandardUserSystemClockCore userClock = PscService.TimeManager.StandardUserSystemClock;

            if (!userClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            isAutomaticCorrectionEnabled = userClock.IsAutomaticCorrectionEnabled();

            return TimeResult.Success;
        }

        [CmifCommand(101)]
        // SetStandardUserSystemClockAutomaticCorrectionEnabled(b8)
        public TimeResult SetStandardUserSystemClockAutomaticCorrectionEnabled(bool isAutomaticCorrectionEnabled)
        {
            SteadyClockCore steadyClock = PscService.TimeManager.StandardSteadyClock;
            StandardUserSystemClockCore userClock = PscService.TimeManager.StandardUserSystemClock;

            if (!userClock.IsInitialized() || !steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            if ((_permissions & TimePermissions.UserSystemClockWritableMask) == 0)
            {
                return TimeResult.PermissionDenied;
            }

            TimeResult result = userClock.SetAutomaticCorrectionEnabled(isAutomaticCorrectionEnabled);

            if (result == TimeResult.Success)
            {
                PscService.TimeManager.SharedMemory.SetAutomaticCorrectionEnabled(isAutomaticCorrectionEnabled);

                SteadyClockTimePoint currentTimePoint = userClock.GetSteadyClockCore().GetCurrentTimePoint();

                userClock.SetAutomaticCorrectionUpdatedTime(currentTimePoint);
                userClock.SignalAutomaticCorrectionEvent();
            }

            return result;
        }

        [CmifCommand(102)] // 5.0.0+
        // GetStandardUserSystemClockInitialYear() -> u32
        public TimeResult GetStandardUserSystemClockInitialYear(out uint initialYear)
        {
            initialYear = 0;
            
            // This is only implemented in glue's StaticService.
            return TimeResult.NotImplemented;
        }

        [CmifCommand(200)] // 3.0.0+
        // IsStandardNetworkSystemClockAccuracySufficient() -> bool
        public TimeResult IsStandardNetworkSystemClockAccuracySufficient(out bool isAccuracySufficient)
        {
            isAccuracySufficient =
                PscService.TimeManager.StandardNetworkSystemClock.IsStandardNetworkSystemClockAccuracySufficient();

            return TimeResult.Success;
        }

        [CmifCommand(201)] // 6.0.0+
        // GetStandardUserSystemClockAutomaticCorrectionUpdatedTime() -> nn::time::SteadyClockTimePoint
        public TimeResult GetStandardUserSystemClockAutomaticCorrectionUpdatedTime(out SteadyClockTimePoint automaticCorrectionUpdatedTime)
        {
            automaticCorrectionUpdatedTime = default;
            
            StandardUserSystemClockCore userClock = PscService.TimeManager.StandardUserSystemClock;

            if (!userClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            automaticCorrectionUpdatedTime = userClock.GetAutomaticCorrectionUpdatedTime();

            return TimeResult.Success;
        }

        [CmifCommand(300)] // 4.0.0+
        // CalculateMonotonicSystemClockBaseTimePoint(nn::time::SystemClockContext) -> s64
        public TimeResult CalculateMonotonicSystemClockBaseTimePoint(SystemClockContext otherContext, out long baseTimePoint)
        {
            baseTimePoint = 0;
            
            SteadyClockCore steadyClock = PscService.TimeManager.StandardSteadyClock;

            if (!steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            SteadyClockTimePoint currentTimePoint = steadyClock.GetCurrentTimePoint();

            TimeResult result = TimeResult.TimeMismatch;

            if (currentTimePoint.ClockSourceId == otherContext.SteadyTimePoint.ClockSourceId)
            {
                TimeSpanType ticksTimeSpan = TimeSpanType.FromTicks(TickSource.Count, TickSource.Frequency);
                baseTimePoint = otherContext.Offset + currentTimePoint.TimePoint - ticksTimeSpan.ToSeconds();

                result = TimeResult.Success;
            }

            return result;
        }

        [CmifCommand(400)] // 4.0.0+
        // GetClockSnapshot(u8) -> buffer<nn::time::sf::ClockSnapshot, 0x1a>
        public TimeResult GetClockSnapshot(byte type, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] Span<ClockSnapshot> clockSnapshot)
        {
            TimeResult result = PscService.TimeManager.StandardUserSystemClock.GetClockContext(out SystemClockContext userContext);

            if (result == TimeResult.Success)
            {
                result = PscService.TimeManager.StandardNetworkSystemClock.GetClockContext(out SystemClockContext networkContext);

                if (result == TimeResult.Success)
                {
                    result = GetClockSnapshotFromSystemClockContextInternal(userContext, networkContext, type, out clockSnapshot[0]);
                }
            }

            return result;
        }

        [CmifCommand(401)] // 4.0.0+
        // GetClockSnapshotFromSystemClockContext(u8, nn::time::SystemClockContext, nn::time::SystemClockContext) -> buffer<nn::time::sf::ClockSnapshot, 0x1a>
        public TimeResult GetClockSnapshotFromSystemClockContext(
            byte type, 
            SystemClockContext userContext, 
            SystemClockContext networkContext,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] Span<ClockSnapshot> clockSnapshot)
        {
            TimeResult result = GetClockSnapshotFromSystemClockContextInternal(userContext, networkContext, type, out clockSnapshot[0]);

            return result;
        }

        [CmifCommand(500)] // 4.0.0+
        // CalculateStandardUserSystemClockDifferenceByUser(buffer<nn::time::sf::ClockSnapshot, 0x19>, buffer<nn::time::sf::ClockSnapshot, 0x19>) -> nn::TimeSpanType
        public TimeResult CalculateStandardUserSystemClockDifferenceByUser(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot1, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot2, 
            out TimeSpanType timeDifference)
        {
            timeDifference = TimeSpanType.FromSeconds(clockSnapshot1.UserContext.Offset - clockSnapshot2.UserContext.Offset);

            if (clockSnapshot2.UserContext.SteadyTimePoint.ClockSourceId != clockSnapshot1.UserContext.SteadyTimePoint.ClockSourceId || (clockSnapshot2.IsAutomaticCorrectionEnabled && clockSnapshot1.IsAutomaticCorrectionEnabled))
            {
                timeDifference = new TimeSpanType(0);
            }

            return TimeResult.Success;
        }

        [CmifCommand(501)] // 4.0.0+
        // CalculateSpanBetween(buffer<nn::time::sf::ClockSnapshot, 0x19>, buffer<nn::time::sf::ClockSnapshot, 0x19>) -> nn::TimeSpanType
        public TimeResult CalculateSpanBetween(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot1,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot2,
            out TimeSpanType timeBetween)
        {
            timeBetween = default;

            TimeResult resultCode = clockSnapshot1.SteadyClockTimePoint.GetSpanBetween(clockSnapshot2.SteadyClockTimePoint, out long timeSpan);

            if (resultCode != TimeResult.Success)
            {
                resultCode = TimeResult.TimeNotFound;

                if (clockSnapshot1.NetworkTime != 0 && clockSnapshot2.NetworkTime != 0)
                {
                    timeBetween = TimeSpanType.FromSeconds(clockSnapshot2.NetworkTime - clockSnapshot1.NetworkTime);
                    resultCode = TimeResult.Success;
                }
            }
            else
            {
                timeBetween = TimeSpanType.FromSeconds(timeSpan);
            }

            return resultCode;
        }

        private TimeResult GetClockSnapshotFromSystemClockContextInternal(SystemClockContext userContext, SystemClockContext networkContext, byte type, out ClockSnapshot clockSnapshot)
        {
            clockSnapshot = new ClockSnapshot();

            SteadyClockCore steadyClockCore = PscService.TimeManager.StandardSteadyClock;
            SteadyClockTimePoint currentTimePoint = steadyClockCore.GetCurrentTimePoint();

            clockSnapshot.IsAutomaticCorrectionEnabled = PscService.TimeManager.StandardUserSystemClock.IsAutomaticCorrectionEnabled();
            clockSnapshot.UserContext = userContext;
            clockSnapshot.NetworkContext = networkContext;
            clockSnapshot.SteadyClockTimePoint = currentTimePoint;

            TimeResult result = PscService.TimeManager.TimeZone.Manager.GetDeviceLocationName(out LocationName deviceLocationName);

            if (result != TimeResult.Success)
            {
                return result;
            }
            
            clockSnapshot.LocationName = deviceLocationName;

            result = ClockSnapshot.GetCurrentTime(out clockSnapshot.UserTime, currentTimePoint, clockSnapshot.UserContext);

            if (result == TimeResult.Success)
            {
                result = PscService.TimeManager.TimeZone.Manager.ToCalendarTimeWithMyRules(clockSnapshot.UserTime, out CalendarInfo userCalendarInfo);

                if (result == TimeResult.Success)
                {
                    clockSnapshot.UserCalendarTime = userCalendarInfo.Time;
                    clockSnapshot.UserCalendarAdditionalTime = userCalendarInfo.AdditionalInfo;

                    if (ClockSnapshot.GetCurrentTime(out clockSnapshot.NetworkTime, currentTimePoint, clockSnapshot.NetworkContext) != TimeResult.Success)
                    {
                        clockSnapshot.NetworkTime = 0;
                    }

                    result = PscService.TimeManager.TimeZone.Manager.ToCalendarTimeWithMyRules(clockSnapshot.NetworkTime, out CalendarInfo networkCalendarInfo);

                    if (result == TimeResult.Success)
                    {
                        clockSnapshot.NetworkCalendarTime = networkCalendarInfo.Time;
                        clockSnapshot.NetworkCalendarAdditionalTime = networkCalendarInfo.AdditionalInfo;
                        clockSnapshot.Type = type;

                        // Probably a version field?
                        clockSnapshot.Unknown = 0;
                    }
                }
            }

            return result;
        }
    }
}
