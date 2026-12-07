using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Omm.Detail
{
    interface IOperationModeManager : IServiceObject
    {
        public OmmResult GetDefaultDisplayResolutionChangeEvent(out int eventHandle);
    }
}
