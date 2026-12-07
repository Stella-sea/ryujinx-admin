using LibHac.Ncm;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Pm.Detail
{
    interface IDebugMonitorInterface : IServiceObject
    {
        public PmResult GetApplicationProcessId(out ulong pid);
        public PmResult GetProcessInfo(ulong pid, out int processHandle, out ProgramLocation programLocation, out OverrideStatus overrideStatus);

    }
}
