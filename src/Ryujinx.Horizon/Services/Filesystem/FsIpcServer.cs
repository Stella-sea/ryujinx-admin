using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Filesystem
{
    sealed class FsIpcServer : IpcServer
    {
        private const int FspSrvMaxSessionsCount = 59;
        private const int FspPrMaxSessionsCount = 1;
        private const int FspLdrMaxSessionsCount = 1;
        private const int TotalMaxSessionsCount = FspSrvMaxSessionsCount + FspPrMaxSessionsCount + FspLdrMaxSessionsCount;

        private const int PointerBufferSize = 0x800;
        private const int MaxDomains = 61;
        private const int MaxDomainObjects = 16384;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private FsServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Fs FsServer}";
            
            _serverManager = new FsServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)FsPortIndex.Server,          ServiceName.Encode("fsp-srv"), FspSrvMaxSessionsCount);
            _serverManager.RegisterServer((int)FsPortIndex.ProgramRegistry, ServiceName.Encode("fsp-pr"),  FspPrMaxSessionsCount);
            _serverManager.RegisterServer((int)FsPortIndex.Loader,          ServiceName.Encode("fsp-ldr"), FspLdrMaxSessionsCount);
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
