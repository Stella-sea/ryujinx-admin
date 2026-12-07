namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class EphemeralNetworkSystemClockCore : SystemClockCore
    {
        public EphemeralNetworkSystemClockCore(SteadyClockCore steadyClockCore) : base(steadyClockCore) { }
    }
}
