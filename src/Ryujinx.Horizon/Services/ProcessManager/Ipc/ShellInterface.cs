using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Sdk.Pm;
using Ryujinx.Horizon.Sdk.Pm.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.ProcessManager.Ipc
{
    partial class ShellInterface : IShellInterface
    {
        [CmifCommand(6)]
        // GetApplicationProcessIdForShell() -> u64
        public PmResult GetApplicationProcessIdForShell(out ulong pid)
        {
            pid = 0;
            
            // FIXME: This is wrong
            // TODO: Change this when we will have a way to process via a PM like interface.
            foreach (KProcess process in Device.Current.System.Processes.Values)
            {
                if (process.IsApplication)
                {
                    pid = process.Pid;

                    return PmResult.Success;
                }
            }

            return PmResult.ProcessNotFound;
        }
    }
}
