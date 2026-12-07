using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IProcessWindingController : IServiceObject
    {
        public AmResult GetLaunchReason(out AppletProcessLaunchReason appletProcessLaunchReason);
    }
}
