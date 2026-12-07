using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class HomeMenuFunctions : IHomeMenuFunctions
    {
        private readonly KEvent _channelEvent;
        private int _channelEventHandle;

        public HomeMenuFunctions()
        {
            // TODO: Signal this Event somewhere in future.
            _channelEvent = new KEvent();
        }

        [CmifCommand(10)]
        // RequestToGetForeground()
        public AmResult RequestToGetForeground()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(21)]
        // GetPopFromGeneralChannelEvent() -> handle<copy>
        public AmResult GetPopFromGeneralChannelEvent([CopyHandle] out int eventHandle)
        {
            if (_channelEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_channelEvent.ReadableEvent, out _channelEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _channelEventHandle;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }
    }
}
