using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Visrv.Sf
{
    interface IManagerDisplayService : IServiceObject
    {
        public ViResult GetDisplayResolution(ulong displayId, out ulong width, out ulong height);
        public ViResult CreateManagedLayer(uint layerFlags, ulong displayId, AppletResourceUserId appletResourceUserId, out ulong layerId);
        public ViResult DestroyManagedLayer(ulong layerId);
        public ViResult CreateStrayLayer(
            uint layerFlags,
            ulong displayId,
            out ulong layerId,
            out ulong nativeWindowSize,
            Span<byte> nativeWindow);
        
        public ViResult AddToLayerStack(uint unknown, ulong layerId);
        public ViResult SetLayerVisibility(bool visible, ulong layerId);
    }
}
