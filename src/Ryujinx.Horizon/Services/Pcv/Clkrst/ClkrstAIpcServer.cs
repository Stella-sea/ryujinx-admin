using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Pcv.Clkrst
{
    public sealed class ClkrstAIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 1;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 1;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        // The real service handles both the clkrst and clkrst:a servers use the same thread, we can't really do that so we make separate threads
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Pcv ClkrstAServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new Ipc.ArbitrationManager(),ServiceName.Encode("clkrst:a"), MaxSessionsCount);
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
