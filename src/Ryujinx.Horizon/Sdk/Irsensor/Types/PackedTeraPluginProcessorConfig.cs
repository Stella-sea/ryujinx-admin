using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Irsensor.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x8, Pack = 0x4)]
    public struct PackedTeraPluginProcessorConfig
    {
        public uint RequiredMcuVersion;
        public byte Mode;
        public byte Unknown1;
        public byte Unknown2;
        public byte Unknown3;
    }
}
