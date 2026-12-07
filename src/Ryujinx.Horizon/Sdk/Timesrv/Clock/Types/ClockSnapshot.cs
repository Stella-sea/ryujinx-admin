using Ryujinx.Horizon.Sdk.Timesrv.TimeZone.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0xD0)]
    struct ClockSnapshot
    {
        public SystemClockContext UserContext;
        public SystemClockContext NetworkContext;
        public long UserTime;
        public long NetworkTime;
        public CalendarTime UserCalendarTime;
        public CalendarTime NetworkCalendarTime;
        public CalendarAdditionalInfo UserCalendarAdditionalTime;
        public CalendarAdditionalInfo NetworkCalendarAdditionalTime;
        public SteadyClockTimePoint SteadyClockTimePoint;

        public LocationName LocationName;

        [MarshalAs(UnmanagedType.I1)]
        public bool IsAutomaticCorrectionEnabled;
        public byte Type;
        public ushort Unknown;
        

        public static TimeResult GetCurrentTime(out long currentTime, SteadyClockTimePoint steadyClockTimePoint, SystemClockContext context)
        {
            currentTime = 0;

            if (steadyClockTimePoint.ClockSourceId == context.SteadyTimePoint.ClockSourceId)
            {
                currentTime = steadyClockTimePoint.TimePoint + context.Offset;

                return TimeResult.Success;
            }

            return TimeResult.TimeMismatch;
        }
    }
}
