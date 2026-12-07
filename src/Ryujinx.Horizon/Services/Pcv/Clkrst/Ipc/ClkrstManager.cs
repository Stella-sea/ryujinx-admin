using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Clkrst;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Pcv;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Pcv.Clkrst.Ipc
{
    partial class ClkrstManager : IClkrstManager, IDisposable
    {
        private SystemEventType _moduleStateTableEvent;

        public ClkrstManager()
        {
            Os.CreateSystemEvent(out _moduleStateTableEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        [CmifCommand(0)]
        // OpenSession(u32 device_code, u32 unk) -> object<nn::clkrst::IClkrstSession>
        public PcvResult OpenSession(DeviceCode deviceCode, uint unknown, out IClkrstSession session)
        {
            // TODO: Service checks the deviceCode and the unk value.

            session = new ClkrstSession(deviceCode, unknown);

            return PcvResult.Success;
        }

        [CmifCommand(4)]
        // GetModuleStateTableEvent() -> handle<copy>
        public PcvResult GetClkrstStateTableUpdateEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _moduleStateTableEvent);

            return PcvResult.Success;
        }

        [CmifCommand(5)]
        // GetModuleStateTableMaxCount() -> u32 max_count
        public PcvResult GetClkrstStateTableCount(out uint maxCount)
        {
            maxCount = 26u;

            return PcvResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _moduleStateTableEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
