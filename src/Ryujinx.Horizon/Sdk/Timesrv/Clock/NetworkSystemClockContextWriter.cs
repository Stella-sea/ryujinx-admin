namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class NetworkSystemClockContextWriter : SystemClockContextUpdateCallback
    {
        private readonly TimeSharedMemory _sharedMemory;

        public NetworkSystemClockContextWriter(TimeSharedMemory sharedMemory)
        {
            _sharedMemory = sharedMemory;
        }

        protected override TimeResult Update()
        {
            _sharedMemory.UpdateNetworkSystemClockContext(Context);

            return TimeResult.Success;
        }
    }
}
