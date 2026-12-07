using Ryujinx.Horizon.Exceptions;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Timesrv.Clock;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.TimeZone;
using Ryujinx.Horizon.Services.Psc;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv
{
    public class TimeManager
    {
        public StandardSteadyClockCore StandardSteadyClock { get; }
        public TickBasedSteadyClockCore TickBasedSteadyClock { get; }
        public StandardLocalSystemClockCore StandardLocalSystemClock { get; }
        public StandardNetworkSystemClockCore StandardNetworkSystemClock { get; }
        public StandardUserSystemClockCore StandardUserSystemClock { get; }
        public TimeZoneContentManager TimeZone { get; }
        public EphemeralNetworkSystemClockCore EphemeralNetworkSystemClock { get; }
        public TimeSharedMemory SharedMemory { get; }
        public LocalSystemClockContextWriter LocalClockContextWriter { get; }
        public NetworkSystemClockContextWriter NetworkClockContextWriter { get; }
        public EphemeralNetworkSystemClockContextWriter EphemeralClockContextWriter { get; }

        // TODO: 9.0.0+ power states and alarms

        public TimeManager(ulong pa)
        {
            KPageList timePageList = new();
            timePageList.AddRange(pa, PscService.TimeSize / KPageTableBase.PageSize);
            SharedMemoryStorage sharedStorage = new(timePageList);
            KSharedMemory sharedMemory = new(sharedStorage, 0, 0, KMemoryPermission.Read);
            
            StandardSteadyClock = new StandardSteadyClockCore();
            TickBasedSteadyClock = new TickBasedSteadyClockCore();
            StandardLocalSystemClock = new StandardLocalSystemClockCore(StandardSteadyClock);
            StandardNetworkSystemClock = new StandardNetworkSystemClockCore(StandardSteadyClock);
            StandardUserSystemClock = new StandardUserSystemClockCore(StandardLocalSystemClock, StandardNetworkSystemClock);
            TimeZone = new TimeZoneContentManager();
            EphemeralNetworkSystemClock = new EphemeralNetworkSystemClockCore(TickBasedSteadyClock);
            SharedMemory = new TimeSharedMemory(sharedMemory, sharedStorage, PscService.TimeSize);
            LocalClockContextWriter = new LocalSystemClockContextWriter(SharedMemory);
            NetworkClockContextWriter = new NetworkSystemClockContextWriter(SharedMemory);
            EphemeralClockContextWriter = new EphemeralNetworkSystemClockContextWriter();

            InitializeTimeZone();
        }

        public void InitializeTimeZone()
        {
            TimeZone.Initialize(this);
        }

        public void SetupStandardSteadyClock(UInt128 clockSourceId, TimeSpanType setupValue, TimeSpanType internalOffset, TimeSpanType testOffset, bool isRtcResetDetected)
        {
            SetupInternalStandardSteadyClock(clockSourceId, setupValue, internalOffset, testOffset, isRtcResetDetected);

            TimeSpanType currentTimePoint = StandardSteadyClock.GetCurrentRawTimePoint();

            SharedMemory.SetupStandardSteadyClock(clockSourceId, currentTimePoint);

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        private void SetupInternalStandardSteadyClock(UInt128 clockSourceId, TimeSpanType setupValue, TimeSpanType internalOffset, TimeSpanType testOffset, bool isRtcResetDetected)
        {
            StandardSteadyClock.SetClockSourceId(clockSourceId);
            StandardSteadyClock.SetSetupValue(setupValue);
            StandardSteadyClock.SetInternalOffset(internalOffset);
            StandardSteadyClock.SetTestOffset(testOffset);

            if (isRtcResetDetected)
            {
                StandardSteadyClock.SetRtcReset();
            }

            StandardSteadyClock.MarkInitialized();

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        public void SetupStandardLocalSystemClock(SystemClockContext clockContext, long posixTime)
        {
            StandardLocalSystemClock.SetUpdateCallbackInstance(LocalClockContextWriter);

            SteadyClockTimePoint currentTimePoint = StandardLocalSystemClock.GetSteadyClockCore().GetCurrentTimePoint();
            if (currentTimePoint.ClockSourceId == clockContext.SteadyTimePoint.ClockSourceId)
            {
                StandardLocalSystemClock.SetSystemClockContext(clockContext);
            }
            else
            {
                if (StandardLocalSystemClock.SetCurrentTime(posixTime) != TimeResult.Success)
                {
                    throw new InternalServiceException("Cannot set current local time");
                }
            }

            StandardLocalSystemClock.MarkInitialized();

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        public void SetupStandardNetworkSystemClock(SystemClockContext clockContext, TimeSpanType sufficientAccuracy)
        {
            StandardNetworkSystemClock.SetUpdateCallbackInstance(NetworkClockContextWriter);

            if (StandardNetworkSystemClock.SetSystemClockContext(clockContext) != TimeResult.Success)
            {
                throw new InternalServiceException("Cannot set network SystemClockContext");
            }

            StandardNetworkSystemClock.SetStandardNetworkClockSufficientAccuracy(sufficientAccuracy);
            StandardNetworkSystemClock.MarkInitialized();

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        public void SetupTimeZoneManager(LocationName locationName, SteadyClockTimePoint timeZoneUpdatedTimePoint, uint totalLocationNameCount, UInt128 timeZoneRuleVersion, Span<byte> timeZoneBinarySpan)
        {
            if (TimeZone.Manager.SetDeviceLocationNameWithTimeZoneRule(locationName, timeZoneBinarySpan) != TimeResult.Success)
            {
                throw new InternalServiceException("Cannot set DeviceLocationName with a given TimeZoneBinary");
            }

            TimeZone.Manager.SetUpdatedTime(timeZoneUpdatedTimePoint, true);
            TimeZone.Manager.SetTotalLocationNameCount(totalLocationNameCount);
            TimeZone.Manager.SetTimeZoneRuleVersion(timeZoneRuleVersion);
            TimeZone.Manager.MarkInitialized();

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        public void SetupEphemeralNetworkSystemClock()
        {
            EphemeralNetworkSystemClock.SetUpdateCallbackInstance(EphemeralClockContextWriter);
            EphemeralNetworkSystemClock.MarkInitialized();

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        public void SetupStandardUserSystemClock(bool isAutomaticCorrectionEnabled, SteadyClockTimePoint steadyClockTimePoint)
        {
            if (StandardUserSystemClock.SetAutomaticCorrectionEnabled(isAutomaticCorrectionEnabled) != TimeResult.Success)
            {
                throw new InternalServiceException("Cannot set automatic user time correction state");
            }

            StandardUserSystemClock.SetAutomaticCorrectionUpdatedTime(steadyClockTimePoint);
            StandardUserSystemClock.MarkInitialized();

            SharedMemory.SetAutomaticCorrectionEnabled(isAutomaticCorrectionEnabled);

            // TODO: propagate IPC late binding of "time:s" and "time:p"
        }

        public void SetStandardSteadyClockRtcOffset(TimeSpanType rtcOffset)
        {
            StandardSteadyClock.SetSetupValue(rtcOffset);

            TimeSpanType currentTimePoint = StandardSteadyClock.GetCurrentRawTimePoint();

            SharedMemory.SetSteadyClockRawTimePoint(currentTimePoint);
        }
    }
}
