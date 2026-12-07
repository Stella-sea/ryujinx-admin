namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class LocalSystemClockContextWriter : SystemClockContextUpdateCallback
    {
        private readonly TimeSharedMemory _sharedMemory;

        public LocalSystemClockContextWriter(TimeSharedMemory sharedMemory)
        {
            _sharedMemory = sharedMemory;
        }

        protected override TimeResult Update()
        {
            _sharedMemory.UpdateLocalSystemClockContext(Context);

            return TimeResult.Success;
        }
    }
}
