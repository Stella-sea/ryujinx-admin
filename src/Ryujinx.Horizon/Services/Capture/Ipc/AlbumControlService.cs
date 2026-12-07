using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Capsrv;
using Ryujinx.Horizon.Sdk.Capsrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Capture.Ipc
{
    partial class AlbumControlService : IAlbumControlService
    {
        [CmifCommand(33)] // 7.0.0+
        // SetShimLibraryVersion(pid, u64, nn::applet::AppletResourceUserId)
        public CapsResult SetApplicationShimLibraryVersion(
            [ClientProcessId] ulong pid, 
            ulong shimLibraryVersion,
            AppletResourceUserId appletResourceUserId)
        {
            return CaptureService.CaptureManager.SetShimLibraryVersion(pid, shimLibraryVersion, appletResourceUserId);
        }
    }
}
