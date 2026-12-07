using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv;
using Ryujinx.Horizon.Sdk.Visrv.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;

namespace Ryujinx.Horizon.Services.Display.Vi.Ipc
{
    partial class SystemDisplayService : ISystemDisplayService
    {
        private readonly IApplicationDisplayService _applicationDisplayService;

        public SystemDisplayService(IApplicationDisplayService applicationDisplayService)
        {
            _applicationDisplayService = applicationDisplayService;
        }

        [CmifCommand(2205)]
        // SetLayerZ(u64, u64)
        public ViResult SetLayerZ(ulong unknown0, ulong unknown1)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceVi, $"{unknown0}, {unknown1}");

            return ViResult.Success;
        }

        [CmifCommand(2207)]
        // SetLayerVisibility(b8, u64)
        public ViResult SetLayerVisibility(bool visible, ulong layerId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceVi);

            return ViResult.Success;
        }

        [CmifCommand(3200)]
        // GetDisplayMode(u64) -> nn::vi::DisplayModeInfo
        public ViResult GetDisplayMode(ulong displayId, out DisplayModeInfo mode)
        {
            (ulong width, ulong height) = AndroidSurfaceComposerClient.GetDisplayInfo(displayId);
            
            mode = new DisplayModeInfo
            {
                Width = (uint)width, 
                Height = (uint)height, 
                RefreshRate = 60f, 
                Unknown = 0
            };

            Logger.Stub?.PrintStub(LogClass.ServiceVi);

            return ViResult.Success;
        }
    }
}
