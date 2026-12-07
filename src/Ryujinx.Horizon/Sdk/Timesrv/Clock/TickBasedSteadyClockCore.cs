using Ryujinx.Cpu;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class TickBasedSteadyClockCore : SteadyClockCore
    {
        public TickBasedSteadyClockCore() { }

        public override SteadyClockTimePoint GetTimePoint()
        {
            SteadyClockTimePoint result = new()
            {
                TimePoint = 0,
                ClockSourceId = GetClockSourceId(),
            };

            TimeSpanType ticksTimeSpan = TimeSpanType.FromTicks(TickSource.Count, TickSource.Frequency);

            result.TimePoint = ticksTimeSpan.ToSeconds();

            return result;
        }
    }
}
