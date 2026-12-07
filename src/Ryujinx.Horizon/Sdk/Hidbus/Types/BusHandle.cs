using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hidbus.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 8, Size = 8)]
    public struct BusHandle
    {
        public int AbstractedPadId;
        public byte InternalIndex;
        public byte PlayerNumber;
        public byte BusTypeId;
        public byte IsValid;
    }
}
