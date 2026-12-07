using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Pm.Detail
{
    interface IShellInterface : IServiceObject
    {
        public PmResult GetApplicationProcessIdForShell(out ulong pid);
    }
}
