using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Ns.Account
{
    sealed class AccountIpcServer : IpcServer
    {
        private const int AccSuMaxSessionsCount = 8;
        private const int AccU0MaxSessionsCount = 16;
        private const int AccU1MaxSessionsCount = 4;
        private const int TotalMaxSessionsCount = AccSuMaxSessionsCount + AccU0MaxSessionsCount + AccU1MaxSessionsCount;

        private const int PointerBufferSize = 0x2000;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 128;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private AccountServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ns AccountServer}";

            _serverManager = new AccountServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)AccountPortIndex.SuperUser,   ServiceName.Encode("acc:su"), AccSuMaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.Application, ServiceName.Encode("acc:u0"), AccU0MaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.System,      ServiceName.Encode("acc:u1"), AccU1MaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            _serverManager.ServiceRequests();
        }
        
        public override void Stop()
        {
            _serverManager.RequestStopProcessing();
        }

        protected override void Close()
        {
            _serverManager.Dispose();
        }
    }
}
