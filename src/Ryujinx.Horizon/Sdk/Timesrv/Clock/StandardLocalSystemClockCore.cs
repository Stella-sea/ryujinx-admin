namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class StandardLocalSystemClockCore : SystemClockCore
    {
        public StandardLocalSystemClockCore(StandardSteadyClockCore steadyClockCore) : base(steadyClockCore) { }
    }
}
