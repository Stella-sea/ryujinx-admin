using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Ntc.Detail.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Nim.Ntc.Ipc
{
    partial class StaticService : IStaticService
    {
        [CmifCommand(0)]
        // OpenEnsureNetworkClockAvailabilityService(u64) -> object<nn::ntc::detail::service::IEnsureNetworkClockAvailabilityService>
        public NimResult CreateAsyncInterface(ulong unknown, out IEnsureNetworkClockAvailabilityService service)
        {
            service = new EnsureNetworkClockAvailabilityService();

            Logger.Stub?.PrintStub(LogClass.ServiceNtc, new { unknown });

            return NimResult.Success;
        }
    }
}
