using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x40)]
    struct ModelInfo
    {
        public ushort CharacterId;
        public byte CharacterVariant;
        public byte Series;
        public ushort ModelNumber;
        public byte Type;
        public Array57<byte> Reserved;
    }
}
