using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Lp2p.Monitor.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ldn.Lp2p.Ipc
{
    partial class SfMonitorServiceCreator : ISfMonitorServiceCreator
    {
        [CmifCommand(0)]
        // CreateNetworkService(pid, u64, u32) -> object<nn::ldn::detail::ISfService>
        public LdnResult CreateMonitorService([ClientProcessId] ulong pid, ulong reserved, uint input, out ISfMonitorService sfService)
        {
            sfService = new SfMonitorService();

            return LdnResult.Success;
        }
    }
}
