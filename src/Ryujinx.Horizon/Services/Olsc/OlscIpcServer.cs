using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Olsc
{
    sealed class OlscIpcServer : IpcServer
    {
        private const int OlscSMaxSessionsCount = 6;
        private const int OlscUMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = OlscSMaxSessionsCount + OlscUMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 8;
        private const int MaxDomainObjects = 96;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private OlscServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Olsc OlscServer}";

            _serverManager = new OlscServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)AccountPortIndex.SuperUser,   ServiceName.Encode("olsc:s"), OlscSMaxSessionsCount);
            _serverManager.RegisterServer((int)AccountPortIndex.Application, ServiceName.Encode("olsc:u"), OlscUMaxSessionsCount);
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
