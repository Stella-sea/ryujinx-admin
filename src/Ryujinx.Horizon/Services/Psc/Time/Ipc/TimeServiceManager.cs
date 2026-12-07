using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;
using Ryujinx.Horizon.Sdk.Timesrv.Types;
using System;

namespace Ryujinx.Horizon.Services.Psc.Time.Ipc
{
    partial class TimeServiceManager : ITimeServiceManager, IDisposable
    {

        public TimeServiceManager()
        {
            PscService.TimeManager.StandardUserSystemClock.CreateAutomaticCorrectionEvent();
        }

        [CmifCommand(0)]
        // GetStaticServiceAsUser() -> object<nn::timesrv::detail::service::IStaticService>
        public TimeResult GetStaticServiceAsUser(out IStaticService staticService)
        {
            staticService = new StaticService(TimePermissions.User);

            return TimeResult.Success;
        }

        [CmifCommand(5)]
        // GetStaticServiceAsAdmin() -> object<nn::timesrv::detail::service::IStaticService>
        public TimeResult GetStaticServiceAsAdmin(out IStaticService staticService)
        {
            staticService = new StaticService(TimePermissions.Admin);

            return TimeResult.Success;
        }

        [CmifCommand(6)]
        // GetStaticServiceAsRepair() -> object<nn::timesrv::detail::service::IStaticService>
        public TimeResult GetStaticServiceAsRepair(out IStaticService staticService)
        {
            staticService = new StaticService(TimePermissions.Repair);

            return TimeResult.Success;
        }

        [CmifCommand(9)]
        // GetStaticServiceAsServiceManager() -> object<nn::timesrv::detail::service::IStaticService>
        public TimeResult GetStaticServiceAsServiceManager(out IStaticService staticService)
        {
            staticService = new StaticService(TimePermissions.Manufacture);

            return TimeResult.Success;
        }

        [CmifCommand(10)]
        // SetupStandardSteadyClock(nn::util::Uuid clock_source_id, nn::TimeSpanType setup_value,  nn::TimeSpanType internal_offset,  nn::TimeSpanType test_offset, bool is_rtc_reset_detected)
        public TimeResult SetupStandardSteadyClock(
            UInt128 clockSourceId,
            TimeSpanType setupValue,
            TimeSpanType internalOffset,
            TimeSpanType testOffset,
            bool isRtcResetDetected)
        {
            PscService.TimeManager.SetupStandardSteadyClock(clockSourceId, setupValue, internalOffset, testOffset, isRtcResetDetected);

            return TimeResult.Success;
        }

        [CmifCommand(11)]
        // SetupStandardLocalSystemClock(nn::time::SystemClockContext context, nn::time::PosixTime posix_time)
        public TimeResult SetupStandardLocalSystemClock(SystemClockContext clockContext, long posixTime)
        {
            PscService.TimeManager.SetupStandardLocalSystemClock(clockContext, posixTime);

            return TimeResult.Success;
        }

        [CmifCommand(12)]
        // SetupStandardNetworkSystemClock(nn::time::SystemClockContext context, nn::TimeSpanType sufficient_accuracy)
        public TimeResult SetupStandardNetworkSystemClock(SystemClockContext clockContext, TimeSpanType sufficientAccuracy)
        {
            PscService.TimeManager.SetupStandardNetworkSystemClock(clockContext, sufficientAccuracy);

            return TimeResult.Success;
        }

        [CmifCommand(13)]
        // SetupStandardUserSystemClock(bool automatic_correction_enabled, nn::time::SteadyClockTimePoint steady_clock_timepoint)
        public TimeResult SetupStandardUserSystemClock(bool isAutomaticCorrectionEnabled, SteadyClockTimePoint steadyClockTimePoint)
        {
            PscService.TimeManager.SetupStandardUserSystemClock(isAutomaticCorrectionEnabled, steadyClockTimePoint);

            return TimeResult.Success;
        }

        [CmifCommand(14)]
        // SetupTimeZoneManager(nn::time::LocationName location_name, nn::time::SteadyClockTimePoint timezone_update_timepoint, u32 total_location_name_count, nn::time::TimeZoneRuleVersion timezone_rule_version, buffer<nn::time::TimeZoneBinary, 0x21> timezone_binary)
        public TimeResult SetupTimeZoneManager(
            LocationName locationName,
            SteadyClockTimePoint timeZoneUpdateTimePoint,
            uint totalLocationNameCount,
            UInt128 timeZoneRuleVersion,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> timeZoneBinary)
        {
            PscService.TimeManager.SetupTimeZoneManager(locationName, timeZoneUpdateTimePoint, totalLocationNameCount, timeZoneRuleVersion, timeZoneBinary);

            return TimeResult.Success;
        }

        [CmifCommand(15)]
        // SetupEphemeralNetworkSystemClock()
        public TimeResult SetupEphemeralNetworkSystemClock()
        {
            PscService.TimeManager.SetupEphemeralNetworkSystemClock();

            return TimeResult.Success;
        }

        [CmifCommand(50)]
        // Unknown50() -> handle<copy>
        public TimeResult GetStandardLocalClockOperationEvent([CopyHandle] out int eventHandle)
        {
            // TODO: figure out the usage of this event
            throw new NotImplementedException();
        }

        [CmifCommand(51)]
        // Unknown51() -> handle<copy>
        public TimeResult GetStandardNetworkClockOperationEventForServiceManager([CopyHandle] out int eventHandle)
        {
            // TODO: figure out the usage of this event
            throw new NotImplementedException();
        }

        [CmifCommand(52)]
        // Unknown52() -> handle<copy>
        public TimeResult GetEphemeralNetworkClockOperationEventForServiceManager([CopyHandle] out int eventHandle)
        {
            // TODO: figure out the usage of this event
            throw new NotImplementedException();
        }

        [CmifCommand(60)]
        // GetStandardUserSystemClockAutomaticCorrectionEvent() -> handle<copy>
        public TimeResult GetStandardUserSystemClockAutomaticCorrectionEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = PscService.TimeManager.StandardUserSystemClock.GetAutomaticCorrectionReadableEventHandle();

            return TimeResult.Success;
        }

        [CmifCommand(100)]
        // SetStandardSteadyClockRtcOffset(nn::TimeSpanType rtc_offset)
        public TimeResult SetStandardSteadyClockBaseTime(TimeSpanType rtcOffset)
        {
            PscService.TimeManager.SetStandardSteadyClockRtcOffset(rtcOffset);

            return TimeResult.Success;
        }

        [CmifCommand(200)]
        // GetAlarmRegistrationEvent() -> handle<copy>
        public TimeResult GetClosestAlarmUpdatedEvent([CopyHandle] out int eventHandle)
        {
            // TODO
            throw new NotImplementedException();
        }

        [CmifCommand(201)]
        // UpdateSteadyAlarms()
        public TimeResult CheckAndSignalAlarms()
        {
            // TODO
            throw new NotImplementedException();
        }

        [CmifCommand(202)]
        // TryGetNextSteadyClockAlarmSnapshot() -> (bool, nn::time::SteadyClockAlarmSnapshot)
        public TimeResult GetClosestAlarmInfo()
        {
            // TODO
            throw new NotImplementedException();
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                PscService.TimeManager.StandardUserSystemClock.DestroyAutomaticCorrectionEvent();
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
