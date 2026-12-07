using Ryujinx.Common.Utilities;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public abstract class SteadyClockCore
    {
        private UInt128 _clockSourceId;
        private bool _isRtcResetDetected;
        private bool _isInitialized;

        public SteadyClockCore()
        {
            _clockSourceId = Random.Shared.NextUInt128();
            _isRtcResetDetected = false;
            _isInitialized = false;
        }

        public UInt128 GetClockSourceId()
        {
            return _clockSourceId;
        }

        public void SetClockSourceId(UInt128 clockSourceId)
        {
            _clockSourceId = clockSourceId;
        }

        public void SetRtcReset()
        {
            _isRtcResetDetected = true;
        }

        public virtual TimeSpanType GetTestOffset()
        {
            return new TimeSpanType(0);
        }

        public virtual void SetTestOffset(TimeSpanType testOffset) { }

        public TimeResult GetRtcValue(out ulong rtcValue)
        {
            rtcValue = 0;

            return TimeResult.NotImplemented;
        }

        public bool IsRtcResetDetected()
        {
            return _isRtcResetDetected;
        }

        public TimeResult GetSetupResultValue()
        {
            return TimeResult.Success;
        }

        public virtual TimeSpanType GetInternalOffset()
        {
            return new TimeSpanType(0);
        }

        public virtual void SetInternalOffset(TimeSpanType internalOffset) { }

        public virtual SteadyClockTimePoint GetTimePoint()
        {
            // TickSource.Source
            throw new NotImplementedException();
        }

        public virtual TimeSpanType GetCurrentRawTimePoint()
        {
            SteadyClockTimePoint timePoint = GetTimePoint();

            return TimeSpanType.FromSeconds(timePoint.TimePoint);
        }

        public SteadyClockTimePoint GetCurrentTimePoint()
        {
            SteadyClockTimePoint result = GetTimePoint();

            result.TimePoint += GetTestOffset().ToSeconds();
            result.TimePoint += GetInternalOffset().ToSeconds();

            return result;
        }

        public bool IsInitialized()
        {
            return _isInitialized;
        }

        public void MarkInitialized()
        {
            _isInitialized = true;
        }
    }
}
