using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;

namespace Ryujinx.Horizon.Sdk.Timesrv.Detail.Service
{
    interface ISteadyClock : IServiceObject
    {
        public TimeResult GetCurrentTimePoint(out SteadyClockTimePoint currentTimePoint);
        public TimeResult GetTestOffset(out TimeSpanType testOffset);
        public TimeResult SetTestOffset(TimeSpanType testOffset);
        public TimeResult GetRtcValue(out ulong rtcValue);
        public TimeResult IsRtcResetDetected(out bool isRtcResetDetected);
        public TimeResult GetSetupResultValue(out uint setupResultValue);
        public TimeResult GetInternalOffset(out TimeSpanType internalOffset);
        public TimeResult SetInternalOffset(TimeSpanType internalOffset);
    }
}
