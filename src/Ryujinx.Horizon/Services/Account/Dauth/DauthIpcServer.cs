using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Account.Dauth
{
    public sealed class DauthIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 16;

        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 16;
        private const int MaxDomainObjects = 128;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Account DauthServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new Ipc.Service(), ServiceName.Encode("dauth:0"), MaxSessionsCount);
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
