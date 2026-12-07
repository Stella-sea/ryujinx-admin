using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Impl;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class ManagerForApplication : IManagerForApplication
    {
        protected readonly ManagerServer ManagerServer;

        public ManagerForApplication(Uid userId)
        {
            ManagerServer = new ManagerServer(userId);
        }

        [CmifCommand(0)]
        // CheckAvailability()
        public AccountResult CheckAvailability()
        {
            return ManagerServer.CheckAvailability();
        }

        [CmifCommand(1)]
        // GetAccountId() -> nn::account::NetworkServiceAccountId
        public AccountResult GetAccountId(out NetworkServiceAccountId accountId)
        {
            return ManagerServer.GetAccountId(out accountId);
        }

        [CmifCommand(2)]
        // EnsureIdTokenCacheAsync() -> object<nn::account::detail::IAsyncContext>
        public AccountResult EnsureIdTokenCacheAsync(out IAsyncContext asyncContext)
        {
            AccountResult resultCode = ManagerServer.EnsureIdTokenCacheAsync(out asyncContext);

            return resultCode;
        }

        [CmifCommand(3)]
        // LoadIdTokenCacheDeprecated() -> (u32 id_token_cache_size, buffer<bytes, 6>)
        public AccountResult LoadIdTokenCacheDeprecated(out uint idTokenCacheSize, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> idTokenCache)
        {
            return ManagerServer.LoadIdTokenCache(out idTokenCacheSize, idTokenCache);
        }

        [CmifCommand(4)] // 19.0.0+
        // LoadIdTokenCache() -> (u32 id_token_cache_size, buffer<bytes, 6>)
        public AccountResult LoadIdTokenCache(out uint idTokenCacheSize, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> idTokenCache)
        {
            return ManagerServer.LoadIdTokenCache(out  idTokenCacheSize, idTokenCache);
        }

        [CmifCommand(130)]
        // GetNintendoAccountUserResourceCacheForApplication() -> (nn::account::NintendoAccountId, nn::account::nas::NasUserBaseForApplication, buffer<bytes, 6>)
        public AccountResult GetNintendoAccountUserResourceCacheForApplication(
            out long nintendoAccountId, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x68)] Span<byte> nasUserBaseForApplication,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> unknown)
        {
            return ManagerServer.GetNintendoAccountUserResourceCacheForApplication(out nintendoAccountId, nasUserBaseForApplication, unknown);
        }

        [CmifCommand(160)] // 5.0.0+
        // StoreOpenContext()
        public AccountResult StoreOpenContext()
        {
            return ManagerServer.StoreOpenContext();
        }

        [CmifCommand(170)] // 6.0.0+
        // LoadNetworkServiceLicenseKindAsync() -> object<nn::account::detail::IAsyncContextForLoginForOnlinePlay>
        public AccountResult LoadNetworkServiceLicenseKindAsync(out IAsyncContextForLoginForOnlinePlay asyncContext)
        {
            AccountResult resultCode = ManagerServer.LoadNetworkServiceLicenseKindAsync(out asyncContext);

            return resultCode;
        }
    }
}
