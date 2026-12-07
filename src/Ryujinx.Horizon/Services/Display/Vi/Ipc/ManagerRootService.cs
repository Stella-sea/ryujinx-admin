using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv;
using Ryujinx.Horizon.Sdk.Visrv.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;

namespace Ryujinx.Horizon.Services.Display.Vi.Ipc
{
    partial class ManagerRootService : IManagerRootService
    {
        [CmifCommand(2)]
        // GetDisplayService(u32) -> object<nn::visrv::sf::IApplicationDisplayService>
        public ViResult GetDisplayService(ViPrivilege privilege, out IApplicationDisplayService applicationDisplayService)
        {
            ViPermission permission = privilege == ViPrivilege.Privileged ? ViPermission.Manager : ViPermission.Application;

            applicationDisplayService = new ApplicationDisplayService(permission);

            return ViResult.Success;
        }
    }
}
