using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Nim.Ntc.Ipc;

namespace Ryujinx.Horizon.Services.Nim.Ntc
{
    public sealed class NtcIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 16;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 32;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Nim NtcServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new StaticService(), ServiceName.Encode("ntc"), MaxSessionsCount);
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
