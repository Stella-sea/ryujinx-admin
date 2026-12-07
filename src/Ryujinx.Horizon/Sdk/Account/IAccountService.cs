using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Account
{
    interface IAccountService : IServiceObject
    {
        public AccountResult GetUserCount(out uint count);
        public AccountResult GetUserExistence(Uid uid, out bool exists);
        public AccountResult ListAllUsers(Span<Uid> users);
        public AccountResult ListOpenUsers(Span<Uid> users);
        public AccountResult GetLastOpenedUser(out Uid user);
        public AccountResult GetProfile(Uid uid, out IProfile profile);
        public AccountResult IsUserRegistrationRequestPermitted(ulong pid, out bool permitted);
        public AccountResult TrySelectUserWithoutInteraction(bool isNetworkServiceAccountRequired, out Uid user);
    }
}
