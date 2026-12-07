using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.HosBinder.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x1C, Pack = 1)]
    public struct BufferInfo
    {
        public ulong FrameNumber;
        public TimeSpanType QueueTime;
        public TimeSpanType PresentationTime;
        public BufferState State;
    }
}
