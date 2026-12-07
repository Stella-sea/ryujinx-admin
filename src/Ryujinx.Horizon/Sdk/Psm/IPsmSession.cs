using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Psm
{
    interface IPsmSession : IServiceObject
    {
        public PsmResult BindStateChangeEvent(out int eventHandle);
        public PsmResult UnbindStateChangeEvent();
        public PsmResult SetChargerTypeChangeEventEnabled(bool enabled);
        public PsmResult SetPowerSupplyChangeEventEnabled(bool enabled);
        public PsmResult SetBatteryVoltageStateChangeEventEnabled(bool enabled);
    }
}
