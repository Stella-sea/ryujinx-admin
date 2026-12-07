using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Erpt.Sprofile.Ipc;

namespace Ryujinx.Horizon.Services.Erpt.Sprofile
{
    sealed class SprofIpcServer : IpcServer
    {
        private const int SprofBgMaxSessionsCount = 2;
        private const int SprofSpMaxSessionsCount = 10;
        private const int TotalMaxSessionsCount = SprofBgMaxSessionsCount + SprofSpMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 12;
        private const int MaxDomainObjects = 42;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Erpt SprofServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ServiceGetter(), ServiceName.Encode("sprof:bg"), SprofBgMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceGetter(), ServiceName.Encode("sprof:sp"), SprofSpMaxSessionsCount);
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
