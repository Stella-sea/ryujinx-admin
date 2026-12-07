using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SystemClockContext
    {
        public long Offset;
        public SteadyClockTimePoint SteadyTimePoint;
    }
}
