using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Common;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugMouse
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DebugMouseState : ISampledDataStruct
    {
        public ulong SamplingNumber;
        public int X;
        public int Y;
        public int DeltaX;
        public int DeltaY;
        public int WheelDeltaX;
        public int WheelDeltaY;
        public DebugMouseButton Buttons;
        public DebugMouseAttribute Attributes;
    }
}
