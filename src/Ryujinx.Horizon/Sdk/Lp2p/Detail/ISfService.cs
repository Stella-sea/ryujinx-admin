using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Lp2p.Types;
using Ryujinx.Horizon.Sdk.Settings.Factory;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Lp2p.Detail
{
    interface ISfService : IServiceObject
    {
        public LdnResult Initialize(out int reserved);
        public LdnResult CreateGroup(Span<byte> groupInfo);
        public LdnResult DestroyGroup()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }

        public LdnResult SendToOtherGroup(
            MacAddress address,
            GroupId groupId,
            short frequency,
            short channel,
            uint messageFlag,
            Span<byte> buffer);

        public LdnResult RecvFromOtherGroup(
            uint messageFlag,
            Span<byte> buffer,
            out MacAddress address,
            out short frequency,
            out short channel,
            out uint outSize,
            out int unknown);
    }
}
