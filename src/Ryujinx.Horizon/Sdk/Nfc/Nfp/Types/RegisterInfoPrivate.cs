using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Mii.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x100)]
    public struct RegisterInfoPrivate
    {
        public StoreData MiiStoreData;
        public ushort FirstWriteYear;
        public byte FirstWriteMonth;
        public byte FirstWriteDay;
        public Array41<byte> Nickname;
        public byte FontRegion;
    }
}
