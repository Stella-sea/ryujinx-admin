using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class AccountServiceForSystemService : AccountService, IAccountServiceForSystemService
    {
        public AccountServiceForSystemService(AccountPortIndex portIndex) : base(portIndex) { }

        [CmifCommand(102)]
        // GetBaasAccountManagerForSystemService(nn::account::Uid) -> object<nn::account::baas::IManagerForApplication>
        public AccountResult GetBaasAccountManagerForSystemService(Uid user, out IManagerForSystemService manager)
        {
            manager = null;
            
            if (user == default)
            {
                return AccountResult.NullArgument;
            }

            manager = new ManagerForSystemService(user);

            // Doesn't occur in our case.
            // return ResultCode.NullObject;

            return AccountResult.Success;
        }

        [CmifCommand(140)] // 6.0.0+
        // ListQualifiedUsers() -> array<nn::account::Uid, 0xa>
        public AccountResult ListQualifiedUsers([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<Uid> users)
        {
            return ApplicationServiceServer.ListQualifiedUsers(users);
        }
    }
}
