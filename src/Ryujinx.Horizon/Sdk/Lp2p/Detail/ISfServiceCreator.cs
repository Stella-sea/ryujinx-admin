using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Lp2p.Detail
{
    interface ISfServiceCreator : IServiceObject
    {
        public LdnResult CreateNetworkService(ulong pid, ulong reserved, uint input, out ISfService sfService);
        public LdnResult CreateNetworkServiceMonitor(ulong pid, ulong reserved, out ISfServiceMonitor sfServiceMonitor);
    }
}
