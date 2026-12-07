using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Irsensor.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10)]
    public struct ImageTransferProcessorState
    {
        public ulong SamplingNumber;
        public uint AmbientNoiseLevel;
        public uint Reserved;
    }
}
