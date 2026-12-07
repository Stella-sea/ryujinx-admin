using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Capsrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Capsrv.Sf
{
    interface IAlbumApplicationService : IServiceObject
    {
        public CapsResult SetShimLibraryVersion(
            ulong pid,
            ulong shimLibraryVersion,
            AppletResourceUserId appletResourceUserId);

        public CapsResult GetAlbumFileList0AafeAruidDeprecated(
            ulong pid,
            AlbumFileContents fileContents,
            long startTime,
            long endTime,
            AppletResourceUserId appletResourceUserId,
            out ulong count,
            Span<ApplicationAlbumFileEntry> buffer);

        public CapsResult GetAlbumFileList3AaeAruidDeprecated(
            ulong pid,
            AlbumFileContents fileContents,
            AlbumFileDateTime startTime,
            AlbumFileDateTime endTime,
            AppletResourceUserId appletResourceUserId,
            out ulong count,
            Span<ApplicationAlbumEntry> buffer);
    }
}
