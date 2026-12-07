using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Lp2p.Detail;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Ldn.Lp2p.Ipc
{
    partial class SfServiceMonitor : ISfServiceMonitor, IDisposable
    {
        private SystemEventType _stateChangeEvent;
        private SystemEventType _jointEvent;

        public SfServiceMonitor()
        {
            Os.CreateSystemEvent(out _stateChangeEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
            Os.CreateSystemEvent(out _jointEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        [CmifCommand(0)]
        // Initialize()
        public LdnResult Initialize(out int reserved)
        {
            reserved = 0;

            return LdnResult.Success;
        }

        [CmifCommand(256)]
        // AttachNetworkInterfaceStateChangeEvent() -> handle<copy>
        public LdnResult AttachNetworkInterfaceStateChangeEvent([CopyHandle] out int handle)
        {
            handle = Os.GetReadableHandleOfSystemEvent(ref _stateChangeEvent);

            return LdnResult.Success;
        }

        [CmifCommand(288)]
        // GetGroupInfo(buffer<nn::lp2p::GroupInfo, 0x32>)
        public LdnResult GetGroupInfo([Buffer(HipcBufferFlags.Out | HipcBufferFlags.FixedSize | HipcBufferFlags.AutoSelect, 0x200)] Span<byte> groupInfo)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }

        [CmifCommand(296)]
        // GetGroupInfo2(buffer<nn::lp2p::GroupInfo, 0x32>, buffer<nn::lp2p::GroupInfo, 0x31>)
        public LdnResult GetGroupInfo2(
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.FixedSize | HipcBufferFlags.AutoSelect, 0x200)] Span<byte> groupInfoOut,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.FixedSize | HipcBufferFlags.AutoSelect, 0x200)] Span<byte> groupInfoIn)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }

        [CmifCommand(312)]
        // GetIpConfig(buffer<unknown<0x100>, 0x1a>)
        public LdnResult GetIpConfig([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x100)] Span<byte> buffer)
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

        [CmifCommand(328)]
        // AttachJoinEvent() -> handle<copy>
        public LdnResult AttachJoinEvent([CopyHandle] out int handle)
        {
            handle = Os.GetReadableHandleOfSystemEvent(ref _jointEvent);

            return LdnResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _stateChangeEvent);
                Os.DestroySystemEvent(ref _jointEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
