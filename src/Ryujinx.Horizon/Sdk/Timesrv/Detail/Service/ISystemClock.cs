using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;

namespace Ryujinx.Horizon.Sdk.Timesrv.Detail.Service
{
    interface ISystemClock : IServiceObject
    {
        public TimeResult GetCurrentTime(out long posixTime);
        public TimeResult SetCurrentTime(long posixTime);
        public TimeResult GetSystemClockContext(out SystemClockContext systemClockContext);
        public TimeResult SetSystemClockContext(SystemClockContext systemClockContext);
        public TimeResult GetOperationEventReadableHandle(out int eventHandle);
    }
}
