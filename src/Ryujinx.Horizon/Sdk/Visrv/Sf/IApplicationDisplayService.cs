using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.HosBinder;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Visrv.Sf
{
    interface IApplicationDisplayService : IServiceObject
    {
        public ViResult GetRelayService(out IHOSBinderDriver relayService);
        public ViResult GetSystemDisplayService(out ISystemDisplayService systemDisplayService);
        public ViResult GetManagerDisplayService(out IManagerDisplayService managerDisplayService);
        public ViResult GetIndirectDisplayTransactionService(out IHOSBinderDriver indirectDisplayTransactionService);
        public ViResult ListDisplays(out ulong count, Span<DisplayInfo> displayInfo);
        public ViResult OpenDisplay(DisplayName name, out ulong displayId);
        public ViResult OpenDefaultDisplay(out ulong displayId);
        public ViResult CloseDisplay(ulong displayId);
        public ViResult SetDisplayEnabled(uint enabled, ulong displayId);
        public ViResult GetDisplayResolution(ulong displayId, out ulong width, out ulong height);
        public ViResult OpenLayer(
            ulong pid,
            DisplayName name, 
            ulong layerId, 
            AppletResourceUserId appletResourceUserId, 
            out ulong nativeWindowSize, 
            Span<byte> nativeWindow);
        
        public ViResult CloseLayer(ulong layerId);
        public ViResult CreateStrayLayer(
            uint layerFlags, 
            ulong displayId, 
            out ulong layerId,
            out ulong nativeWindowSize, 
            Span<byte> nativeWindow);
        
        public ViResult DestroyStrayLayer(ulong layerId);
        public ViResult SetLayerScalingMode(SourceScalingMode sourceScalingMode, ulong layerId);
        public ViResult ConvertScalingMode(SourceScalingMode sourceScalingMode, out DestinationScalingMode destinationScalingMode);
        
        public ViResult GetIndirectLayerImageMap(
            long layerWidth,
            long layerHeight,
            long layerHandle,
            AppletResourceUserId appletResourceUserId,
            ulong pid,
            out long width,
            out long height,
            Span<byte> buffer);
        
        public ViResult GetIndirectLayerImageRequiredMemoryInfo(
            ulong width, 
            ulong height, 
            out ulong size,
            out ulong alignment);
        
        public ViResult GetDisplayVSyncEvent(ulong displayId, out int eventHandle);
    }
}
