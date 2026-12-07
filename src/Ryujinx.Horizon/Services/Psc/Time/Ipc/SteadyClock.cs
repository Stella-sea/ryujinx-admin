using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;

namespace Ryujinx.Horizon.Services.Psc.Time.Ipc
{
    partial class SteadyClock : ISteadyClock
    {
        private readonly SteadyClockCore _steadyClock;
        private readonly bool _writePermission;
        private readonly bool _bypassUninitializedClock;

        public SteadyClock(SteadyClockCore steadyClock, bool writePermission, bool bypassUninitializedClock)
        {
            _steadyClock = steadyClock;
            _writePermission = writePermission;
            _bypassUninitializedClock = bypassUninitializedClock;
        }

        [CmifCommand(0)]
        // GetCurrentTimePoint() -> nn::time::SteadyClockTimePoint
        public TimeResult GetCurrentTimePoint(out SteadyClockTimePoint currentTimePoint)
        {
            currentTimePoint = default;
            
            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            currentTimePoint = _steadyClock.GetCurrentTimePoint();

            return TimeResult.Success;
        }

        [CmifCommand(2)]
        // GetTestOffset() -> nn::TimeSpanType
        public TimeResult GetTestOffset(out TimeSpanType testOffset)
        {
            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                testOffset = default;
                
                return TimeResult.UninitializedClock;
            }

            testOffset = _steadyClock.GetTestOffset();

            return TimeResult.Success;
        }

        [CmifCommand(3)]
        // SetTestOffset(nn::TimeSpanType)
        public TimeResult SetTestOffset(TimeSpanType testOffset)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            _steadyClock.SetTestOffset(testOffset);

            return TimeResult.Success;
        }

        [CmifCommand(100)] // 2.0.0+
        // GetRtcValue() -> u64
        public TimeResult GetRtcValue(out ulong rtcValue)
        {
            rtcValue = 0;
            
            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            TimeResult result = _steadyClock.GetRtcValue(out rtcValue);

            return result;
        }

        [CmifCommand(101)] // 2.0.0+
        // IsRtcResetDetected() -> bool
        public TimeResult IsRtcResetDetected(out bool isRtcResetDetected)
        {
            isRtcResetDetected = false;
            
            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            isRtcResetDetected = _steadyClock.IsRtcResetDetected();

            return TimeResult.Success;
        }

        [CmifCommand(102)] // 2.0.0+
        // GetSetupResultValue() -> u32
        public TimeResult GetSetupResultValue(out uint setupResultValue)
        {
            setupResultValue = 0;
            
            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            setupResultValue = (uint)_steadyClock.GetSetupResultValue();

            return TimeResult.Success;
        }

        [CmifCommand(200)] // 3.0.0+
        // GetInternalOffset() -> nn::TimeSpanType
        public TimeResult GetInternalOffset(out TimeSpanType internalOffset)
        {
            internalOffset = default;
            
            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            internalOffset = _steadyClock.GetInternalOffset();

            return TimeResult.Success;
        }

        [CmifCommand(201)] // 3.0.0-3.0.2
        // SetInternalOffset(nn::TimeSpanType)
        public TimeResult SetInternalOffset(TimeSpanType internalOffset)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            if (!_bypassUninitializedClock && !_steadyClock.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            _steadyClock.SetInternalOffset(internalOffset);

            return TimeResult.Success;
        }
    }
}
