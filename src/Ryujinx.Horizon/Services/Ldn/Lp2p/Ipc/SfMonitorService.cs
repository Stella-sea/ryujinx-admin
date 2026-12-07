using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Lp2p.Monitor.Detail;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Ldn.Lp2p.Ipc
{
    partial class SfMonitorService : ISfMonitorService
    {
        [CmifCommand(0)]
        // Initialize()
        public LdnResult Initialize(out int reserved)
        {
            reserved = 0;

            return LdnResult.Success;
        }
        
        [CmifCommand(288)]
        // GetGroupInfo(buffer<nn::lp2p::GroupInfo, 0x32>)
        public LdnResult GetGroupInfo([Buffer(HipcBufferFlags.Out | HipcBufferFlags.FixedSize | HipcBufferFlags.AutoSelect, 0x200)] Span<byte> groupInfo)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }
        
        [CmifCommand(320)]
        // GetLinkLevel() -> u32
        public LdnResult GetLinkLevel(out uint linkLevel)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            linkLevel = 0;

            return LdnResult.Success;
        }
    }
}
