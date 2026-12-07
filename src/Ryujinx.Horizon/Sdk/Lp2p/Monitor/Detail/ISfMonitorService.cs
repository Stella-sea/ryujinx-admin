using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Lp2p.Monitor.Detail
{
    interface ISfMonitorService : IServiceObject
    {
        public LdnResult Initialize(out int reserved);
        public LdnResult GetGroupInfo(Span<byte> groupInfo);
        public LdnResult GetLinkLevel(out uint linkLevel);
    }
}
