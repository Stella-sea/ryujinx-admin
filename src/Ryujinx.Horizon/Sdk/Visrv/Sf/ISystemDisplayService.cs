using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;

namespace Ryujinx.Horizon.Sdk.Visrv.Sf
{
    interface ISystemDisplayService : IServiceObject
    {
        public ViResult SetLayerZ(ulong unknown0, ulong unknown1);
        public ViResult SetLayerVisibility(bool visible, ulong layerId);
        public ViResult GetDisplayMode(ulong displayId, out DisplayModeInfo mode);
    }
}
