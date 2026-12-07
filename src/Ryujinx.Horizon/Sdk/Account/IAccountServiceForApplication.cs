using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Account
{
    interface IAccountServiceForApplication : IAccountService
    {
        public AccountResult InitializeApplicationInfo(ulong pid);
        public AccountResult GetBaasAccountManagerForApplication(Uid userId, out IManagerForApplication manager);
        public AccountResult CheckNetworkServiceAvailabilityAsync(out IAsyncContext asyncContext);
        public AccountResult StoreSaveDataThumbnail(Uid userId, Span<byte> image);
        public AccountResult ClearSaveDataThumbnail(Uid userId);
        public AccountResult LoadOpenContext(Uid userId, out IManagerForApplication manager);
        public AccountResult ListOpenContextStoredUsers(Span<Uid> users);
        public AccountResult ListQualifiedUsers(Span<Uid> users);
        public AccountResult IsUserAccountSwitchLocked(out bool isLocked);
    }
}
