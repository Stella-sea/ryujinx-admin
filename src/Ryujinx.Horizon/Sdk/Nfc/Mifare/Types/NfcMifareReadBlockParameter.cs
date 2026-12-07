using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nfc.Mifare.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x18)]
    struct NfcMifareReadBlockParameter
    {
        public byte SectorNumber;
        public Array7<byte> Reserved;
        public NfcSectorKey SectorKey;
    }
}
