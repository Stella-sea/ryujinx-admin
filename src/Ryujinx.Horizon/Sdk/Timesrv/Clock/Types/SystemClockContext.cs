using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct SystemClockContext
    {
        public long Offset;
        public SteadyClockTimePoint SteadyTimePoint;
    }
}
