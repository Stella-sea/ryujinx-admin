using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Capsrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Capsrv.Sf
{
    interface IScreenShotApplicationService : IServiceObject
    {
        public CapsResult SetShimLibraryVersion(
            ulong pid, 
            ulong shimLibraryVersion,
            AppletResourceUserId appletResourceUserId);
        
        public CapsResult SaveScreenShotEx0(
            ulong pid,
            ScreenShotAttribute screenShotAttribute,
            uint unknown,
            AppletResourceUserId appletResourceUserId,
            Span<byte> screenshotBuffer,
            out ApplicationAlbumEntry applicationAlbumEntry);
        
        public CapsResult SaveScreenShotEx1(
            ulong pid,
            ScreenShotAttribute screenShotAttribute,
            uint unknown,
            AppletResourceUserId appletResourceUserId,
            Span<ApplicationData> applicationDataBuffer,
            Span<byte> screenshotBuffer,
            out ApplicationAlbumEntry applicationAlbumEntry);
        
        public CapsResult SaveScreenShotEx2(
            ScreenShotAttribute screenShotAttribute,
            uint unknown,
            AppletResourceUserId appletResourceUserId,
            Span<UserIdList> userIdListBuffer,
            Span<byte> screenshotBuffer,
            out ApplicationAlbumEntry applicationAlbumEntry);
    }
}
