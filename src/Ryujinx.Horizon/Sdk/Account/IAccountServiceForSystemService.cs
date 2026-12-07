using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Account
{
    interface IAccountServiceForSystemService : IAccountService
    {
        public AccountResult GetBaasAccountManagerForSystemService(Uid user, out IManagerForSystemService manager);
        public AccountResult ListQualifiedUsers(Span<Uid> users);
    }
}
