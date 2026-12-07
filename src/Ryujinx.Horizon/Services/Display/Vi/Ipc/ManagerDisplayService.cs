using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Visrv;
using Ryujinx.Horizon.Sdk.Visrv.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;
using Ryujinx.Horizon.Services.AppletManager;
using Ryujinx.Horizon.Services.NvnFlinger;
using System;

namespace Ryujinx.Horizon.Services.Display.Vi.Ipc
{
    partial class ManagerDisplayService : IManagerDisplayService
    {
        private readonly IApplicationDisplayService _applicationDisplayService;

        public ManagerDisplayService(IApplicationDisplayService applicationDisplayService)
        {
            _applicationDisplayService = applicationDisplayService;
        }

        [CmifCommand(1102)]
        // GetDisplayResolution(u64 display_id) -> (u64 width, u64 height)
        public ViResult GetDisplayResolution(ulong displayId, out ulong width, out ulong height)
        {
            (width, height) = AndroidSurfaceComposerClient.GetDisplayInfo(displayId);

            return ViResult.Success;
        }

        [CmifCommand(2010)]
        // CreateManagedLayer(u32, u64, nn::applet::AppletResourceUserId) -> u64
        public ViResult CreateManagedLayer(uint layerFlags, ulong displayId, AppletResourceUserId appletResourceUserId, out ulong layerId)
        {
            ulong pid = AmService.AppletManager.AppletResourceUserIds.GetData<ulong>((int)appletResourceUserId.Id);

            NvnFlingerService.SurfaceFlinger.CreateLayer(out layerId, pid);
            NvnFlingerService.SurfaceFlinger.SetRenderLayer(layerId);

            return ViResult.Success;
        }

        [CmifCommand(2011)]
        // DestroyManagedLayer(u64)
        public ViResult DestroyManagedLayer(ulong layerId)
        {
            return NvnFlingerService.SurfaceFlinger.DestroyManagedLayer(layerId);
        }

        [CmifCommand(2012)] // 7.0.0+
        // CreateStrayLayer(u32, u64) -> (u64, u64, buffer<bytes, 6>)
        public ViResult CreateStrayLayer(
            uint layerFlags,
            ulong displayId,
            out ulong layerId,
            out ulong nativeWindowSize,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> nativeWindow)
        {
            return _applicationDisplayService.CreateStrayLayer(
                layerFlags,
                displayId,
                out layerId,
                out nativeWindowSize,
                nativeWindow);
        }

        [CmifCommand(6000)]
        // AddToLayerStack(u32, u64)
        public ViResult AddToLayerStack(uint unknown, ulong layerId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceVi, $"{unknown}, {layerId}");

            return ViResult.Success;
        }

        [CmifCommand(6002)]
        // SetLayerVisibility(b8, u64)
        public ViResult SetLayerVisibility(bool visible, ulong layerId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceVi);

            return ViResult.Success;
        }
    }
}
