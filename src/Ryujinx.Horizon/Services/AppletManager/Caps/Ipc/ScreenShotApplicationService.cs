using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Capsrv;
using Ryujinx.Horizon.Sdk.Capsrv.Sf;
using Ryujinx.Horizon.Sdk.Capsrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Capture;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Caps.Ipc
{
    // [Service("caps:su")] // 6.0.0+
    partial class ScreenShotApplicationService : IScreenShotApplicationService
    {
        private const ulong ScreenshotDataSize = 0x384000;
        private const ulong ApplicationDataSize = 0x404;
        
        [CmifCommand(32)] // 7.0.0+
        // SetShimLibraryVersion(pid, u64, nn::applet::AppletResourceUserId)
        public CapsResult SetShimLibraryVersion(
            [ClientProcessId] ulong pid, 
            ulong shimLibraryVersion,
            AppletResourceUserId appletResourceUserId)
        {
            return CaptureService.CaptureManager.SetShimLibraryVersion(pid, shimLibraryVersion, appletResourceUserId);
        }

        [CmifCommand(203)]
        // SaveScreenShotEx0(bytes<0x40> ScreenShotAttribute, u32 unknown, u64 AppletResourceUserId, pid, buffer<bytes, 0x45> ScreenshotData) -> bytes<0x20> ApplicationAlbumEntry
        public CapsResult SaveScreenShotEx0(
            [ClientProcessId] ulong pid,
            ScreenShotAttribute screenShotAttribute,
            uint unknown,
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> screenshotBuffer,
            out ApplicationAlbumEntry applicationAlbumEntry)
        {
            // TODO: Use the ScreenShotAttribute.

            applicationAlbumEntry = default;

            if ((ulong)screenshotBuffer.Length < ScreenshotDataSize)
            {
                Logger.Warning?.PrintMsg(
                    LogClass.ServiceCaps,
                    $"Invalid screenshot buffer size 0x{screenshotBuffer.Length:X}; expected at least 0x{ScreenshotDataSize:X}.");

                return CapsResult.NullInputBuffer;
            }

            CapsResult resultCode = CaptureService.CaptureManager.SaveScreenShot(screenshotBuffer, appletResourceUserId, Device.Current.System.GetProcessByPid(pid).TitleId, out applicationAlbumEntry);

            return resultCode;
        }

        [CmifCommand(205)] // 8.0.0+
        // SaveScreenShotEx1(bytes<0x40> ScreenShotAttribute, u32 unknown, u64 AppletResourceUserId, pid, buffer<bytes, 0x15> ApplicationData, buffer<bytes, 0x45> ScreenshotData) -> bytes<0x20> ApplicationAlbumEntry
        public CapsResult SaveScreenShotEx1(
            [ClientProcessId] ulong pid,
            ScreenShotAttribute screenShotAttribute,
            uint unknown,
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias, 0x404)] Span<ApplicationData> applicationDataBuffer,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> screenshotBuffer,
            out ApplicationAlbumEntry applicationAlbumEntry)
        {
            // TODO: Use the ScreenShotAttribute.

            applicationAlbumEntry = default;

            if ((ulong)screenshotBuffer.Length < ScreenshotDataSize)
            {
                Logger.Warning?.PrintMsg(
                    LogClass.ServiceCaps,
                    $"Invalid screenshot buffer size 0x{screenshotBuffer.Length:X}; expected at least 0x{ScreenshotDataSize:X}.");

                return CapsResult.NullInputBuffer;
            }

            // TODO: Use the application data.

            CapsResult resultCode = CaptureService.CaptureManager.SaveScreenShot(screenshotBuffer, appletResourceUserId, Device.Current.System.GetProcessByPid(pid).TitleId, out applicationAlbumEntry);

            return resultCode;
        }

        [CmifCommand(210)]
        // SaveScreenShotEx2(bytes<0x40> ScreenShotAttribute, u32 unknown, u64 AppletResourceUserId, buffer<bytes, 0x15> UserIdList, buffer<bytes, 0x45> ScreenshotData) -> bytes<0x20> ApplicationAlbumEntry
        public CapsResult SaveScreenShotEx2(
            ScreenShotAttribute screenShotAttribute,
            uint unknown,
            AppletResourceUserId appletResourceUserId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias, 0x88)] Span<UserIdList> userIdListBuffer,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> screenshotBuffer,
            out ApplicationAlbumEntry applicationAlbumEntry)
        {
            // TODO: Use the ScreenShotAttribute.
            
            applicationAlbumEntry = default;

            if ((ulong)screenshotBuffer.Length < ScreenshotDataSize)
            {
                Logger.Warning?.PrintMsg(
                    LogClass.ServiceCaps,
                    $"Invalid screenshot buffer size 0x{screenshotBuffer.Length:X}; expected at least 0x{ScreenshotDataSize:X}.");

                return CapsResult.NullInputBuffer;
            }

            // TODO: Use the userIdList data.

            CapsResult resultCode = CaptureService.CaptureManager.SaveScreenShot(screenshotBuffer, appletResourceUserId, Horizon.GetCurrentProcess().TitleId, out applicationAlbumEntry);

            return resultCode;
        }
    }
}
