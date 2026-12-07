using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv;
using Ryujinx.Horizon.Sdk.Visrv.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;

namespace Ryujinx.Horizon.Services.Display.Vi.Ipc
{
    // [Service("vi:s")]
    partial class SystemRootService : ISystemRootService
    {
        [CmifCommand(1)]
        // GetDisplayService(u32) -> object<nn::visrv::sf::IApplicationDisplayService>
        public ViResult GetDisplayService(ViPrivilege privilege, out IApplicationDisplayService applicationDisplayService)
        {
            ViPermission permission = privilege == ViPrivilege.Privileged ? ViPermission.System : ViPermission.Application;

            applicationDisplayService = new ApplicationDisplayService(permission);

            return ViResult.Success;
        }
    }
}
