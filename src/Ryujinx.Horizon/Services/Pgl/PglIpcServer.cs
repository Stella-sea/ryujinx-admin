using Ryujinx.Horizon.Sdk.Pgl;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Pgl
{
    public sealed class PglIpcServer : IpcServer
    {
        // The Pgl Ipc server uses TIPC
        
        private const int MaxSessionsCount = 7;
        private const int MaxPortsCount = 1;
        
        private PglServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Pgl PglServer}";
            
            _serverManager = new PglServerManager(Allocator, Sm, MaxPortsCount, ManagerOptions.Default, MaxSessionsCount);
            
            _serverManager.RegisterServer((int)PglPortIndex.Pgl, ServiceName.Encode("pgl"), MaxSessionsCount);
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
