using Ryujinx.Common.Utilities;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SteadyClockTimePoint
    {
        public long TimePoint;
        public UInt128 ClockSourceId;

        public readonly TimeResult GetSpanBetween(SteadyClockTimePoint other, out long outSpan)
        {
            outSpan = 0;

            if (ClockSourceId == other.ClockSourceId)
            {
                try
                {
                    outSpan = checked(other.TimePoint - TimePoint);

                    return TimeResult.Success;
                }
                catch (OverflowException)
                {
                    return TimeResult.Overflow;
                }
            }

            return TimeResult.Overflow;
        }

        public static SteadyClockTimePoint GetRandom()
        {
            return new SteadyClockTimePoint
            {
                TimePoint = 0,
                ClockSourceId = Random.Shared.NextUInt128(),
            };
        }
    }
}
