using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Lp2p.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ldn.Lp2p.Ipc
{
    partial class SfServiceCreator : ISfServiceCreator
    {
        [CmifCommand(0)]
        // CreateNetworkService(pid, u64, u32) -> object<nn::ldn::detail::ISfService>
        public LdnResult CreateNetworkService([ClientProcessId] ulong pid, ulong reserved, uint input, out ISfService sfService)
        {
            sfService = new SfService();

            return LdnResult.Success;
        }

        [CmifCommand(8)]
        // CreateNetworkServiceMonitor(pid, u64) -> object<nn::ldn::detail::ISfServiceMonitor>
        public LdnResult CreateNetworkServiceMonitor([ClientProcessId] ulong pid, ulong reserved, out ISfServiceMonitor sfServiceMonitor)
        {
            sfServiceMonitor = new SfServiceMonitor();

            return LdnResult.Success;
        }
    }
}
