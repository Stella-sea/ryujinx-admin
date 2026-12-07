using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Timesrv.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct SteadyClockContext
    {
        public ulong InternalOffset;
        public UInt128 ClockSourceId;
    }
}
