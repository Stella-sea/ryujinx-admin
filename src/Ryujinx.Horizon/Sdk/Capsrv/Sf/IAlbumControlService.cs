using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Capsrv.Sf
{
    interface IAlbumControlService : IServiceObject
    {
        public CapsResult SetApplicationShimLibraryVersion(
            ulong pid, 
            ulong shimLibraryVersion,
            AppletResourceUserId appletResourceUserId);
    }
}
