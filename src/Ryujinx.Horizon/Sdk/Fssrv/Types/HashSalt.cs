using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Fssrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x20, Pack = 8)]
    public struct HashSalt
    {
        public LibHac.Fs.HashSalt LibHac;
    }
}
