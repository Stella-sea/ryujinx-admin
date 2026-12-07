using LibHac.Ncm;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Sdk.Pm;
using Ryujinx.Horizon.Sdk.Pm.Detail;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.ProcessManager.Ipc
{
    partial class DebugMonitorInterface : IDebugMonitorInterface
    {
        [CmifCommand(4)]
        // GetProgramId() -> sf::Out<ncm::ProgramId> out_process_id
        public PmResult GetApplicationProcessId(out ulong pid)
        {
            pid = 0;
            
            // TODO: Not correct as it shouldn't be directly using kernel objects here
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

        [CmifCommand(65000)]
        // AtmosphereGetProcessInfo(os::ProcessId process_id) -> sf::OutCopyHandle out_process_handle, sf::Out<ncm::ProgramLocation> out_loc, sf::Out<cfg::OverrideStatus> out_status
        public PmResult GetProcessInfo(ulong pid, [CopyHandle] out int processHandle, out ProgramLocation programLocation, out OverrideStatus overrideStatus)
        {
            throw new NotImplementedException();
        }
    }
}
