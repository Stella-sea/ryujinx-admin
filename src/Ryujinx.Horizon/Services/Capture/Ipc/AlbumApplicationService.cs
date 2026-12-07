using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Capsrv;
using Ryujinx.Horizon.Sdk.Capsrv.Sf;
using Ryujinx.Horizon.Sdk.Capsrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Capture.Ipc
{
    partial class AlbumApplicationService : IAlbumApplicationService
    {
        [CmifCommand(32)] // 7.0.0+
        // SetShimLibraryVersion(pid, u64, nn::applet::AppletResourceUserId)
        public CapsResult SetShimLibraryVersion(
            [ClientProcessId] ulong pid, 
            ulong shimLibraryVersion,
            AppletResourceUserId appletResourceUserId)
        {
            return CaptureService.CaptureManager.SetShimLibraryVersion(pid, shimLibraryVersion, appletResourceUserId);
        }

        [CmifCommand(102)]
        // GetAlbumFileList0AafeAruidDeprecated(pid, u16 content_type, u64 start_time, u64 end_time, nn::applet::AppletResourceUserId) -> (u64 count, buffer<ApplicationAlbumFileEntry, 0x6>)
        public CapsResult GetAlbumFileList0AafeAruidDeprecated(
            [ClientProcessId] ulong pid,
            AlbumFileContents fileContents,
            long startTime,
            long endTime,
            AppletResourceUserId appletResourceUserId,
            out ulong count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ApplicationAlbumFileEntry> buffer)
        {
            count = 0;
            
            if (fileContents >= AlbumFileContents.ExtraMovie)
            {
                return CapsResult.InvalidContentType;
            }

            // TODO: Service checks if the pid is present in an internal list and returns ResultCode.BlacklistedPid if it is.
            //       The list contents needs to be determined.
            //       Service populate the buffer with a ApplicationAlbumFileEntry related to the pid.

            Logger.Stub?.PrintStub(LogClass.ServiceCaps, new { contentType = fileContents, startTime, endTime, appletResourceUserId });

            return CapsResult.Success;
        }

        [CmifCommand(142)]
        // GetAlbumFileList3AaeAruid(pid, u16 content_type, u64 start_time, u64 end_time, nn::applet::AppletResourceUserId) -> (u64 count, buffer<ApplicationAlbumFileEntry, 0x6>)
        public CapsResult GetAlbumFileList3AaeAruidDeprecated(
            [ClientProcessId] ulong pid,
            AlbumFileContents fileContents,
            AlbumFileDateTime startTime,
            AlbumFileDateTime endTime,
            AppletResourceUserId appletResourceUserId,
            out ulong count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ApplicationAlbumEntry> buffer)
        {
            count = 0;
            
            if (fileContents is > AlbumFileContents.ExtraMovie or AlbumFileContents.Invalid)
            {
                return CapsResult.InvalidContentType;
            }

            // TODO: Service checks if the pid is present in an internal list and returns ResultCode.BlacklistedPid if it is.
            //       The list contents needs to be determined.
            //       Service populate the buffer with a ApplicationAlbumFileEntry related to the pid.

            Logger.Stub?.PrintStub(LogClass.ServiceCaps, new { contentType = fileContents, startTime, endTime, appletResourceUserId });

            return CapsResult.Success;
        }
    }
}
