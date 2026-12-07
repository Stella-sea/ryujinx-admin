using LibHac;
using Ryujinx.Horizon.Sdk.Account.Impl;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Account.Account;
using Ryujinx.Horizon.Services.Account.Dauth;

namespace Ryujinx.Horizon.Services.Account
{
    public sealed class AccountService : ServiceBase, IService
    {
        public static int ServiceCount => 2;

        private static AccountIpcServer _accountServer;
        private static DauthIpcServer _dauthServer;
        
        public static AccountManager AccountManager { get; set; }
        public static HorizonClient AccountClient { get; set; }

        protected override void Run()
        {
            _accountServer = IpcServer.Create<AccountIpcServer>(this);
            _dauthServer = IpcServer.Create<DauthIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _accountServer.Stop();
            _dauthServer.Stop();
        }
    }
}
