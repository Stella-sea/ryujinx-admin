using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv;
using Ryujinx.Horizon.Sdk.Visrv.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;

namespace Ryujinx.Horizon.Services.Display.Vi.Ipc
{
    // [Service("vi:u")]
    partial class ApplicationRootService : IApplicationRootService
    {
        [CmifCommand(0)]
        // GetDisplayService(u32) -> object<nn::visrv::sf::IApplicationDisplayService>
        public ViResult GetDisplayService(ViPrivilege privilege, out IApplicationDisplayService applicationDisplayService)
        {
            applicationDisplayService = null;
            
            if (privilege != ViPrivilege.Unprivileged)
            {
                return ViResult.PermissionDenied;
            }

            applicationDisplayService = new ApplicationDisplayService(ViPermission.Application);

            return ViResult.Success;
        }
    }
}
