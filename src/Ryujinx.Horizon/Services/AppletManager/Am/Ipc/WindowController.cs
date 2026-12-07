using Ryujinx.Audio;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class WindowController : IWindowController
    {
        private readonly ulong _pid;

        public WindowController(ulong pid)
        {
            _pid = pid;
        }

        [CmifCommand(1)]
        // GetAppletResourceUserId() -> nn::applet::AppletResourceUserId
        public ResultCode GetAppletResourceUserId(out AppletResourceUserId appletResourceUserId)
        {
            appletResourceUserId = new AppletResourceUserId((ulong)AmService.AppletManager.AppletResourceUserIds.Add(_pid));

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { appletResourceUserId });

            return ResultCode.Success;
        }

        [CmifCommand(10)]
        // AcquireForegroundRights()
        public ResultCode AcquireForegroundRights()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return ResultCode.Success;
        }
    }
}
