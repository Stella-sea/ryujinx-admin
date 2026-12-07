using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class AsyncContextForLoginForOnlinePlay : AsyncContext, IAsyncContextForLoginForOnlinePlay
    {
        private readonly NetworkServiceLicenseKind? _serviceLicenseKind;

        public AsyncContextForLoginForOnlinePlay(AsyncExecution asyncExecution, NetworkServiceLicenseKind? serviceLicenseKind) : base(asyncExecution)
        {
            _serviceLicenseKind = serviceLicenseKind;
        }

        [CmifCommand(100)]
        // GetNetworkServiceLicenseKind() -> nn::account::NetworkServiceLicenseKind
        public AccountResult GetNetworkServiceLicenseKind(out NetworkServiceLicenseKind licenseKind)
        {
            licenseKind = default;
            
            if (!AsyncExecution.IsInitialized)
            {
                return AccountResult.AsyncExecutionNotInitialized;
            }
            
            int handle = Os.GetReadableHandleOfSystemEvent(ref AsyncExecution.SystemEvent);
            KReadableEvent readableEvent = Horizon.GetCurrentProcess().HandleTable.GetObject<KReadableEvent>(handle);

            if (!readableEvent.IsSignaled())
            {
                return AccountResult.Unknown41;
            }

            if (!_serviceLicenseKind.HasValue)
            {
                return AccountResult.MissingNetworkServiceLicenseKind;
            }

            licenseKind = _serviceLicenseKind.Value;

            return AccountResult.Success;
        }
    }
}
