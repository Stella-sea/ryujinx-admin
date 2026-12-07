using Ryujinx.Horizon.Sdk.News.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Bcat.News.Ipc;

namespace Ryujinx.Horizon.Services.Bcat.News
{
    sealed class NewsIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 8;
        private const int TotalMaxSessionsCount = MaxSessionsCount * 5;

        private const int PointerBufferSize = 0x480;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 16;
        private const int MaxPortsCount = 5;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);

        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Bcat NewsServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ServiceCreator(NewsServicePermissionLevel.Application), ServiceName.Encode("news:p"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator(NewsServicePermissionLevel.Viewer),      ServiceName.Encode("news:v"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator(NewsServicePermissionLevel.Manager),     ServiceName.Encode("news:m"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator(NewsServicePermissionLevel.Control),     ServiceName.Encode("news:c"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator(NewsServicePermissionLevel.Admin),       ServiceName.Encode("news:a"), MaxSessionsCount);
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
