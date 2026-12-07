using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Lp2p.Detail
{
    interface ISfServiceMonitor : IServiceObject
    {
        public LdnResult Initialize(out int reserved);
        public LdnResult AttachNetworkInterfaceStateChangeEvent(out int handle);
        public LdnResult GetGroupInfo(Span<byte> groupInfo);
        public LdnResult GetGroupInfo2(Span<byte> groupInfoOut, Span<byte> groupInfoIn);
        public LdnResult GetIpConfig(Span<byte> buffer);
        public LdnResult GetLinkLevel(out uint linkLevel);
        public LdnResult AttachJoinEvent(out int handle);
    }
}
