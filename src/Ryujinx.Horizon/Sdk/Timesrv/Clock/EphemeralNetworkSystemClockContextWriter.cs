namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class EphemeralNetworkSystemClockContextWriter : SystemClockContextUpdateCallback
    {
        protected override TimeResult Update()
        {
            return TimeResult.Success;
        }
    }
}
