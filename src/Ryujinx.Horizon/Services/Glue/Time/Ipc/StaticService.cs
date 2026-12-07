using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;
using Ryujinx.Horizon.Sdk.Timesrv.Types;
using Ryujinx.Horizon.Services.Psc;
using System;

namespace Ryujinx.Horizon.Services.Glue.Time.Ipc
{
    partial class StaticService : IStaticService
    {
        private readonly Psc.Time.Ipc.StaticService _inner;
        private readonly TimePermissions _permissions;

        public StaticService(int innerHandle, TimePermissions permissions)
        {
            // The real server provides handles to the Glue implementation of IStaticService, but that doesn't work well for us,
            // so we just create new PSC IStaticService manually with the same permissions.
            
            _ = innerHandle;
            _permissions = permissions;
            _inner = new Psc.Time.Ipc.StaticService(permissions);
        }

        [CmifCommand(0)]
        // GetStandardUserSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetStandardUserSystemClock(out ISystemClock systemClock)
        {
            return _inner.GetStandardUserSystemClock(out systemClock);
        }

        [CmifCommand(1)]
        // GetStandardNetworkSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetStandardNetworkSystemClock(out ISystemClock systemClock)
        {
            return _inner.GetStandardNetworkSystemClock(out systemClock);
        }

        [CmifCommand(2)]
        // GetStandardSteadyClock() -> object<nn::timesrv::detail::service::ISteadyClock>
        public TimeResult GetStandardSteadyClock(out ISteadyClock steadyClock)
        {
            return _inner.GetStandardSteadyClock(out steadyClock);
        }

        [CmifCommand(3)]
        // GetTimeZoneService() -> object<nn::timesrv::detail::service::ITimeZoneService>
        public TimeResult GetTimeZoneService(out ITimeZoneService timeZoneService)
        {
            timeZoneService = new TimeZoneService(PscService.TimeManager.TimeZone, (_permissions & TimePermissions.TimeZoneWritableMask) != 0);

            return TimeResult.Success;
        }

        [CmifCommand(4)]
        // GetStandardLocalSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetStandardLocalSystemClock(out ISystemClock systemClock)
        {
            return _inner.GetStandardLocalSystemClock(out systemClock);
        }

        [CmifCommand(5)] // 4.0.0+
        // GetEphemeralNetworkSystemClock() -> object<nn::timesrv::detail::service::ISystemClock>
        public TimeResult GetEphemeralNetworkSystemClock(out ISystemClock systemClock)
        {
            return _inner.GetEphemeralNetworkSystemClock(out systemClock);
        }

        [CmifCommand(20)] // 6.0.0+
        // GetSharedMemoryNativeHandle() -> handle<copy>
        public TimeResult GetSharedMemoryNativeHandle([CopyHandle] out int nativeHandle)
        {
            return _inner.GetSharedMemoryNativeHandle(out nativeHandle);
        }

        [CmifCommand(50)] // 4.0.0+
        // SetStandardSteadyClockInternalOffset(nn::TimeSpanType internal_offset)
        public TimeResult SetStandardSteadyClockInternalOffset(TimeSpanType internalOffset)
        {
            if ((_permissions & TimePermissions.SteadyClockWritableMask) == 0)
            {
                return TimeResult.PermissionDenied;
            }

            // TODO: set:sys SetExternalSteadyClockInternalOffset(internalOffset.ToSeconds())

            return TimeResult.Success;
        }

        [CmifCommand(51)] // 9.0.0+
        // GetStandardSteadyClockRtcValue() -> u64
        public TimeResult GetStandardSteadyClockRtcValue(out ulong rtcValue)
        {
            rtcValue = 0;
            TimeResult result = TimeResult.Success;
            
            // TimeResult result = (TimeResult)IRtcManager.GetExternalRtcValue(out rtcValue);

            return result;
        }

        [CmifCommand(100)]
        // IsStandardUserSystemClockAutomaticCorrectionEnabled() -> bool
        public TimeResult IsStandardUserSystemClockAutomaticCorrectionEnabled(out bool isAutomaticCorrectionEnabled)
        {
            return _inner.IsStandardUserSystemClockAutomaticCorrectionEnabled(out isAutomaticCorrectionEnabled);
        }

        [CmifCommand(101)]
        // SetStandardUserSystemClockAutomaticCorrectionEnabled(b8)
        public TimeResult SetStandardUserSystemClockAutomaticCorrectionEnabled(bool isAutomaticCorrectionEnabled)
        {
            return _inner.SetStandardUserSystemClockAutomaticCorrectionEnabled(isAutomaticCorrectionEnabled);
        }

        [CmifCommand(102)] // 5.0.0+
        // GetStandardUserSystemClockInitialYear() -> u32
        public TimeResult GetStandardUserSystemClockInitialYear(out uint initialYear)
        {
            if (!NxSettings.Settings.TryGetValue("time!standard_user_clock_initial_year", out object standardUserSystemClockInitialYear))
            {
                throw new InvalidOperationException("standard_user_clock_initial_year isn't defined in system settings!");
            }

            initialYear = (uint)standardUserSystemClockInitialYear;

            return TimeResult.Success;
        }

        [CmifCommand(200)] // 3.0.0+
        // IsStandardNetworkSystemClockAccuracySufficient() -> bool
        public TimeResult IsStandardNetworkSystemClockAccuracySufficient(out bool isAccuracySufficient)
        {
            return _inner.IsStandardNetworkSystemClockAccuracySufficient(out isAccuracySufficient);
        }

        [CmifCommand(201)] // 6.0.0+
        // GetStandardUserSystemClockAutomaticCorrectionUpdatedTime() -> nn::time::SteadyClockTimePoint
        public TimeResult GetStandardUserSystemClockAutomaticCorrectionUpdatedTime(out SteadyClockTimePoint automaticCorrectionUpdatedTime)
        {
            return _inner.GetStandardUserSystemClockAutomaticCorrectionUpdatedTime(out automaticCorrectionUpdatedTime);
        }

        [CmifCommand(300)] // 4.0.0+
        // CalculateMonotonicSystemClockBaseTimePoint(nn::time::SystemClockContext) -> s64
        public TimeResult CalculateMonotonicSystemClockBaseTimePoint(SystemClockContext otherContext, out long baseTimePoint)
        {
            return _inner.CalculateMonotonicSystemClockBaseTimePoint(otherContext, out baseTimePoint);
        }

        [CmifCommand(400)] // 4.0.0+
        // GetClockSnapshot(u8) -> buffer<nn::time::sf::ClockSnapshot, 0x1a>
        public TimeResult GetClockSnapshot(byte type, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] Span<ClockSnapshot> clockSnapshot)
        {
            return _inner.GetClockSnapshot(type, clockSnapshot);
        }

        [CmifCommand(401)] // 4.0.0+
        // GetClockSnapshotFromSystemClockContext(u8, nn::time::SystemClockContext, nn::time::SystemClockContext) -> buffer<nn::time::sf::ClockSnapshot, 0x1a>
        public TimeResult GetClockSnapshotFromSystemClockContext(
            byte type, 
            SystemClockContext userContext, 
            SystemClockContext networkContext,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] Span<ClockSnapshot> clockSnapshot)
        {
            return _inner.GetClockSnapshotFromSystemClockContext(type, userContext, networkContext, clockSnapshot);
        }

        [CmifCommand(500)] // 4.0.0+
        // CalculateStandardUserSystemClockDifferenceByUser(buffer<nn::time::sf::ClockSnapshot, 0x19>, buffer<nn::time::sf::ClockSnapshot, 0x19>) -> nn::TimeSpanType
        public TimeResult CalculateStandardUserSystemClockDifferenceByUser(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot1, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot2, 
            out TimeSpanType timeDifference)
        {
            return _inner.CalculateStandardUserSystemClockDifferenceByUser(clockSnapshot1, clockSnapshot2, out timeDifference);
        }

        [CmifCommand(501)] // 4.0.0+
        // CalculateSpanBetween(buffer<nn::time::sf::ClockSnapshot, 0x19>, buffer<nn::time::sf::ClockSnapshot, 0x19>) -> nn::TimeSpanType
        public TimeResult CalculateSpanBetween(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot1,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0xD0)] in ClockSnapshot clockSnapshot2,
            out TimeSpanType timeBetween)
        {
            return _inner.CalculateSpanBetween(clockSnapshot1, clockSnapshot2, out timeBetween);
        }
    }
}
