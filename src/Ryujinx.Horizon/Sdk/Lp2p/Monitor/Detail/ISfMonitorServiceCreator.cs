using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Lp2p.Monitor.Detail
{
    interface ISfMonitorServiceCreator : IServiceObject
    {
        public LdnResult CreateMonitorService(ulong pid, ulong reserved, uint input, out ISfMonitorService sfService);
    }
}
