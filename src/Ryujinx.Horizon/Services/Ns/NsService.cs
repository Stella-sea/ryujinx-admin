using LibHac;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ns.Account;
using Ryujinx.Horizon.Services.Ns.Aoc;
using Ryujinx.Horizon.Services.Ns.ApplicationManager;
using Ryujinx.Horizon.Services.Ns.SystemUpdate;

namespace Ryujinx.Horizon.Services.Ns
{
    public sealed class NsService : ServiceBase, IService
    {
        public static int ServiceCount => 4;

        private static AccountIpcServer _accountServer;
        private static AocIpcServer _aocServer;
        private static ApplicationManagerIpcServer _applicationManagerServer;
        private static SystemUpdateIpcServer _systemUpdateServer;
        
        public static HorizonClient NsClient { get; set; }
        
        protected override void Run()
        {
            _accountServer = IpcServer.Create<AccountIpcServer>(this);
            _aocServer = IpcServer.Create<AocIpcServer>(this);
            _applicationManagerServer = IpcServer.Create<ApplicationManagerIpcServer>(this);
            _systemUpdateServer = IpcServer.Create<SystemUpdateIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _accountServer.Stop();
            _aocServer.Stop();
            _applicationManagerServer.Stop();
            _systemUpdateServer.Stop();
        }
    }
}
