using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Psm;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ptm.Psm.Ipc
{
    partial class PsmSession : IPsmSession
    {
        private SystemEventType _stateChangeEvent;

        public PsmSession()
        {
            Os.CreateSystemEvent(out _stateChangeEvent, EventClearMode.ManualClear, interProcess: true);
        }

        [CmifCommand(0)]
        // BindStateChangeEvent() -> KObject
        public PsmResult BindStateChangeEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _stateChangeEvent);

            Logger.Stub?.PrintStub(LogClass.ServicePsm);

            return PsmResult.Success;
        }

        [CmifCommand(1)]
        // UnbindStateChangeEvent()
        public PsmResult UnbindStateChangeEvent()
        {
            // Since we don't generate new handles with SystemEventType we don't have any handles to close.
            // We just need to close the event when we dispose of the service object.
            
            Logger.Stub?.PrintStub(LogClass.ServicePsm);

            return PsmResult.Success;
        }

        [CmifCommand(2)]
        // SetChargerTypeChangeEventEnabled(u8)
        public PsmResult SetChargerTypeChangeEventEnabled(bool enabled)
        {
            Logger.Stub?.PrintStub(LogClass.ServicePsm, new { enabled });

            return PsmResult.Success;
        }

        [CmifCommand(3)]
        // SetPowerSupplyChangeEventEnabled(u8)
        public PsmResult SetPowerSupplyChangeEventEnabled(bool enabled)
        {
            Logger.Stub?.PrintStub(LogClass.ServicePsm, new { enabled });

            return PsmResult.Success;
        }

        [CmifCommand(4)]
        // SetBatteryVoltageStateChangeEventEnabled(u8)
        public PsmResult SetBatteryVoltageStateChangeEventEnabled(bool enabled)
        {
            Logger.Stub?.PrintStub(LogClass.ServicePsm, new { enabled });

            return PsmResult.Success;
        }
    }
}
