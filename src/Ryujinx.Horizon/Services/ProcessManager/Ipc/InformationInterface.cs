using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Sdk.Pm;
using Ryujinx.Horizon.Sdk.Pm.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.ProcessManager.Ipc
{
    partial class InformationInterface : IInformationInterface
    {
        [CmifCommand(0)]
        // GetProgramId(os::ProcessId process_id) -> sf::Out<ncm::ProgramId> out
        public PmResult GetProgramId(ulong pid, out ulong titleId)
        {
            titleId = 0;
            
            // TODO: Not correct as it shouldn't be directly using kernel objects here
            if (Device.Current.System.Processes.TryGetValue(pid, out KProcess process))
            {
                titleId = process.TitleId;

                return PmResult.Success;
            }

            return PmResult.ProcessNotFound;
        }
    }
}
