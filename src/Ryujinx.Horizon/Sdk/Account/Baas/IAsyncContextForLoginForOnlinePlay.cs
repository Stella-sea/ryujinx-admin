using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Types;

namespace Ryujinx.Horizon.Sdk.Account.Baas
{
    interface IAsyncContextForLoginForOnlinePlay : IAsyncContext
    {
        public AccountResult GetNetworkServiceLicenseKind(out NetworkServiceLicenseKind licenseKind);
    }
}
