using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using AlbumAccessorService = Ryujinx.Horizon.Services.Capture.Ipc.AlbumAccessorService;
using AlbumApplicationService = Ryujinx.Horizon.Services.Capture.Ipc.AlbumApplicationService;

namespace Ryujinx.Horizon.Services.Capture
{
    public sealed class ApplicationIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 16;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 16;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Capture ApplicationServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new AlbumAccessorService(),    ServiceName.Encode("caps:a"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new AlbumApplicationService(), ServiceName.Encode("caps:u"), MaxSessionsCount);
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
