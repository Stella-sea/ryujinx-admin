using Ryujinx.Horizon.Common;

namespace Ryujinx.Horizon.Sdk.Visrv.Types
{
    public class AndroidSurfaceComposerClient
    {
        // NOTE: This is android::SurfaceComposerClient::getDisplayInfo.
        public static (ulong, ulong) GetDisplayInfo(ulong displayId = 0)
        {
            // TODO: This need to be REd, it should returns the driver resolution and more.
            if (Device.Current.System.State.DockedMode)
            {
                return (1920, 1080);
            }
            else
            {
                return (1280, 720);
            }
        }
    }
}
