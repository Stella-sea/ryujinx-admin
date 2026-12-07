using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Irsensor.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x18)]
    public struct PackedImageTransferProcessorConfig
    {
        public long ExposureTime;
        public byte LightTarget;
        public byte Gain;
        public byte IsNegativeImageUsed;
        public byte Reserved1;
        public uint Reserved2;
        public uint RequiredMcuVersion;
        public byte Format;
        public byte Reserved3;
        public ushort Reserved4;
    }
}
