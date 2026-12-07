using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Ntc.Detail.Service
{
    interface IEnsureNetworkClockAvailabilityService : IServiceObject
    {
        public NimResult StartTask();
        public NimResult GetFinishNotificationEvent(out int eventHandle);
        public NimResult GetResult();
        public NimResult Cancel();
    }
}
