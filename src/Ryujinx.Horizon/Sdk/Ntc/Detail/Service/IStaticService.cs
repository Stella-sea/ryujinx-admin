using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Ntc.Detail.Service
{
    interface IStaticService : IServiceObject
    {
        public NimResult CreateAsyncInterface(ulong unknown, out IEnsureNetworkClockAvailabilityService service);
    }
}
