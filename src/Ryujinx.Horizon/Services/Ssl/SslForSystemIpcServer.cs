using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Ssl;

namespace Ryujinx.Horizon.Services.Ssl
{
    sealed class SslForSystemIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 64;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 256;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private SslForSystemServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ssl SslForSystemServer}";
            
            _serverManager = new SslForSystemServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);
            
            _serverManager.RegisterServer((int)SslPortIndex.System, ServiceName.Encode("ssl:s"),  MaxSessionsCount);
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
