using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Sockets.Anif.Ipc;

namespace Ryujinx.Horizon.Services.Sockets.Anif
{
    public sealed class AnifIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 4;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 4;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Sockets AnifServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            // Sockets Service manually constructs the "bsd:nu" string using registers, so the string doesn't show up in the assembly
            _serverManager.RegisterObjectForServer(new SfUserServiceCreator(), ServiceName.Encode("bsd:nu"), MaxSessionsCount);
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
