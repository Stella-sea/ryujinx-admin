using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Capsrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x30)]
    struct ApplicationAlbumFileEntry
    {
        public ApplicationAlbumEntry ApplicationAlbumEntry;
        public AlbumFileDateTime AlbumFileDateTime;
        public ulong Unknown;

    }
}
