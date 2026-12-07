using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Capsrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x404)]
    public struct ApplicationData
    {
        public Array400<byte> UserData;
        public uint UserDataLength;
    }
}
