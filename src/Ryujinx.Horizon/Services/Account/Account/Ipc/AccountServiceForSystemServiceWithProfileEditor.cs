using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class AccountServiceForSystemServiceWithProfileEditor : AccountServiceForSystemService, IAccountServiceForSystemServiceWithProfileEditor
    {
        public AccountServiceForSystemServiceWithProfileEditor(AccountPortIndex portIndex) : base(portIndex) { }
        
        [CmifCommand(205)]
        // GetProfileEditor(nn::account::Uid) -> object<nn::account::profile::IProfileEditor>
        public AccountResult GetProfileEditor(Uid user, out IProfileEditor profileEditor)
        {
            profileEditor = null;
            
            if (!Services.Account.AccountService.AccountManager.TryGetUser(user, out UserProfile userProfile))
            {
                Logger.Warning?.Print(LogClass.ServiceAcc, $"User 0x{user} not found!");

                return AccountResult.UserNotFound;
            }

            profileEditor = new ProfileEditor(userProfile);

            // Doesn't occur in our case.
            // return ResultCode.NullObject;

            return AccountResult.Success;
        }
    }
}
