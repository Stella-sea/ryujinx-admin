using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class ProcessWindingController : IProcessWindingController
    {
        [CmifCommand(0)]
        // GetLaunchReason() -> nn::am::service::AppletProcessLaunchReason
        public AmResult GetLaunchReason(out AppletProcessLaunchReason appletProcessLaunchReason)
        {
            // NOTE: Flag is set by using an internal field.
            appletProcessLaunchReason = new AppletProcessLaunchReason
            {
                Flag = 0,
            };

            return AmResult.Success;
        }
    }
}
