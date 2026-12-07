using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Account.Account
{
    sealed class AccountIpcServer : IpcServer
    {
        private const int AccESuMaxSessionsCount = 8;
        private const int AccEU1MaxSessionsCount = 16;
        private const int AccEU2MaxSessionsCount = 4;
        private const int AccAaMaxSessionsCount = 4;
        private const int AccEMaxSessionsCount = 16;
        private const int TotalMaxSessionsCount = AccESuMaxSessionsCount + AccEU1MaxSessionsCount + AccEU2MaxSessionsCount + AccAaMaxSessionsCount + AccEMaxSessionsCount;

        private const int PointerBufferSize = 0x2000;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 2048;
        private const int MaxPortsCount = 5;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private AccountServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Account AccountServer}";

            _serverManager = new AccountServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)AccountPortIndex.SuperUser, ServiceName.Encode("acc:e:su"), AccESuMaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.System,    ServiceName.Encode("acc:e:u1"), AccEU1MaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.SystemEx,  ServiceName.Encode("acc:e:u2"), AccEU2MaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.Baas,      ServiceName.Encode("acc:aa"),   AccAaMaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.Entity,    ServiceName.Encode("acc:e"),    AccEMaxSessionsCount);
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
