using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Capsrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x40, Pack = 0x4)]
    public struct ScreenShotAttribute
    {
        public uint Unknown0x00; // Always 0
        public AlbumImageOrientation AlbumImageOrientation;
        public uint Unknown0x08; // Always 0
        public uint Unknown0x0C; // Always 1
        public Array30<byte> Unknown0x10; // Always 0
    }
}
