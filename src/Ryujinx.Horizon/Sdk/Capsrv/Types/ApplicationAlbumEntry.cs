using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Capsrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x20)]
    public struct ApplicationAlbumEntry
    {
        public ulong Size;
        public ulong AES256;
        public AlbumFileDateTime AlbumFileDateTime;
        public AlbumStorage AlbumStorage;
        public AlbumFileContents AlbumFileContents;
        public Array5<byte> Padding;
        public byte Unknown0x1f; // Always 1
    }
}
