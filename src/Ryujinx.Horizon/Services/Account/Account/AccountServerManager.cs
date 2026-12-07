using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Account.Account.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Account.Account
{
    class AccountServerManager : ServerManager
    {
        public AccountServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (AccountPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                AccountPortIndex.SuperUser => AcceptImpl(server, new AccountServiceForAdministrator(AccountPortIndex.SuperUser)),
                AccountPortIndex.System    => AcceptImpl(server, new AccountServiceForSystemService(AccountPortIndex.System)),
                AccountPortIndex.SystemEx  => AcceptImpl(server, new AccountServiceForSystemServiceWithProfileEditor(AccountPortIndex.SystemEx)),
                AccountPortIndex.Baas      => AcceptImpl(server, new BaasAccessTokenAccessor()),
                AccountPortIndex.Entity    => AcceptImpl(server, new AccountEntityServiceForAccountPolicy()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
