using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Display.Vi.Ipc;

namespace Ryujinx.Horizon.Services.Display.Vi
{
    sealed class ViIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 64;

        private const int PointerBufferSize = 0x100;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 128;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Display ViServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ApplicationRootService(), ServiceName.Encode("vi:u"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SystemRootService(),      ServiceName.Encode("vi:s"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ManagerRootService(),     ServiceName.Encode("vi:m"), MaxSessionsCount);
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
