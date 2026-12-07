using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Account.Baas
{
    interface IManagerForApplication : IServiceObject
    {
        public AccountResult CheckAvailability();
        public AccountResult GetAccountId(out NetworkServiceAccountId accountId);
        public AccountResult EnsureIdTokenCacheAsync(out IAsyncContext asyncContext);
        public AccountResult LoadIdTokenCacheDeprecated(out uint idTokenCacheSize, Span<byte> idTokenCache);
        public AccountResult LoadIdTokenCache(out uint idTokenCacheSize, Span<byte> idTokenCache);
        public AccountResult GetNintendoAccountUserResourceCacheForApplication(
            out long nintendoAccountId, 
            Span<byte> nasUserBaseForApplication,
            Span<byte> unknown);

        public AccountResult StoreOpenContext();
        public AccountResult LoadNetworkServiceLicenseKindAsync(out IAsyncContextForLoginForOnlinePlay asyncContext);
    }
}
