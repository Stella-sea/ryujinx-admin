using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Lp2p.Detail;
using Ryujinx.Horizon.Sdk.Lp2p.Types;
using Ryujinx.Horizon.Sdk.Settings.Factory;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Ldn.Lp2p.Ipc
{
    partial class SfService : ISfService
    {
        [CmifCommand(0)]
        // Initialize()
        public LdnResult Initialize(out int reserved)
        {
            reserved = 0;

            return LdnResult.Success;
        }

        [CmifCommand(768)]
        // CreateGroup(buffer<nn::lp2p::GroupInfo, 0x31)
        public LdnResult CreateGroup([Buffer(HipcBufferFlags.In | HipcBufferFlags.FixedSize | HipcBufferFlags.AutoSelect, 0x200)] Span<byte> groupInfo)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }

        [CmifCommand(776)]
        // DestroyGroup()
        public LdnResult DestroyGroup()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }

        [CmifCommand(1536)]
        // SendToOtherGroup(nn::lp2p::MacAddress, nn::lp2p::GroupId, s16, s16, u32, buffer<unknown, 0x21>)
        public LdnResult SendToOtherGroup(
            MacAddress address,
            GroupId groupId,
            short frequency,
            short channel,
            uint messageFlag,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> buffer)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }

        [CmifCommand(1544)]
        // RecvFromOtherGroup(u32, buffer<unknown, 0x22>) -> (nn::lp2p::MacAddress, u16, s16, u32, s32)
        public LdnResult RecvFromOtherGroup(
            uint messageFlag,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> buffer,
            out MacAddress address,
            out short frequency,
            out short channel,
            out uint outSize,
            out int unknown)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);
            
            address = default;
            frequency = 0;
            channel = 0;
            outSize = 0;
            unknown = 0;

            return LdnResult.Success;
        }
    }
}
