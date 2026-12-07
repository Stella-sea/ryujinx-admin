using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Impl;
using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class AccountService : IAccountService
    {
        protected readonly ApplicationServiceServer ApplicationServiceServer;

        public AccountService(AccountPortIndex portIndex)
        {
            ApplicationServiceServer = new ApplicationServiceServer(portIndex);
        }

        [CmifCommand(0)]
        // GetUserCount() -> i32
        public AccountResult GetUserCount(out uint count)
        {
            return ApplicationServiceServer.GetUserCountImpl(out count);
        }

        [CmifCommand(1)]
        // GetUserExistence(nn::account::Uid) -> bool
        public AccountResult GetUserExistence(Uid uid, out bool exists)
        {
            return ApplicationServiceServer.GetUserExistenceImpl(uid, out exists);
        }

        [CmifCommand(2)]
        // ListAllUsers() -> array<nn::account::Uid, 0xa>
        public AccountResult ListAllUsers([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<Uid> users)
        {
            return ApplicationServiceServer.ListAllUsers(users);
        }

        [CmifCommand(3)]
        // ListOpenUsers() -> array<nn::account::Uid, 0xa>
        public AccountResult ListOpenUsers([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<Uid> users)
        {
            return ApplicationServiceServer.ListOpenUsers(users);
        }

        [CmifCommand(4)]
        // GetLastOpenedUser() -> nn::account::Uid
        public AccountResult GetLastOpenedUser(out Uid user)
        {
            return ApplicationServiceServer.GetLastOpenedUser(out user);
        }

        [CmifCommand(5)]
        // GetProfile(nn::account::Uid) -> object<nn::account::profile::IProfile>
        public AccountResult GetProfile(Uid uid, out IProfile profile)
        {
            return ApplicationServiceServer.GetProfile(uid, out profile);
        }

        [CmifCommand(50)]
        // IsUserRegistrationRequestPermitted(pid) -> bool
        public AccountResult IsUserRegistrationRequestPermitted([ClientProcessId] ulong pid, out bool permitted)
        {
            // NOTE: pid is unused.

            return ApplicationServiceServer.IsUserRegistrationRequestPermitted(out permitted);
        }

        [CmifCommand(51)]
        // TrySelectUserWithoutInteraction(bool) -> nn::account::Uid
        public AccountResult TrySelectUserWithoutInteraction(bool isNetworkServiceAccountRequired, out Uid user)
        {
            return ApplicationServiceServer.TrySelectUserWithoutInteraction(isNetworkServiceAccountRequired, out user);
        }
    }
}
