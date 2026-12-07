using Ryujinx.Audio;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IWindowController : IServiceObject
    {
        public ResultCode GetAppletResourceUserId(out AppletResourceUserId appletResourceUserId);
        public ResultCode AcquireForegroundRights();
    }
}
