using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ethernet.Anif.Ipc;

namespace Ryujinx.Horizon.Services.Ethernet.Anif
{
    public sealed class AnifIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 10;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 10;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ethernet AnifServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            // Sockets Service manually constructs the "eth:nd" string using registers, so the string doesn't show up in the assembly
            _serverManager.RegisterObjectForServer(new SfDriverServiceCreator(), ServiceName.Encode("eth:nd"), MaxSessionsCount);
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
