using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Types;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class AccountServiceForAdministrator : AccountServiceForSystemServiceWithProfileEditor, IAccountServiceForAdministrator
    {
        public AccountServiceForAdministrator(AccountPortIndex portIndex) : base(portIndex) { }
    }
}
