using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;

namespace Ryujinx.Horizon.Sdk.Visrv.Sf
{
    interface IManagerRootService : IServiceObject
    {
        public ViResult GetDisplayService(ViPrivilege privilege, out IApplicationDisplayService applicationDisplayService);
    }
}
