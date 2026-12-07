using Ryujinx.Common.Memory;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Account.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x80)]
    public struct UserData
    {
        public uint Unknown;
        public uint IconId;
        public byte IconBackgroundColorId;
        private Array7<byte> _padding;
        public UInt128 UnknownId;
        public Array96<byte> UnknownData;
    }
}
