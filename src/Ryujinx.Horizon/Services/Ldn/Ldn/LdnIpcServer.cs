using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ldn.Ldn.Ipc;

namespace Ryujinx.Horizon.Services.Ldn.Ldn
{
    public sealed class LdnIpcServer : ThreadedIpcServer
    {
        private const int LdnUMaxSessionsCount = 3;
        private const int LdnSMaxSessionsCount = 9;
        private const int LdnMMaxSessionsCount = 6;
        private const int TotalMaxSessionsCount = LdnUMaxSessionsCount + LdnSMaxSessionsCount + LdnMMaxSessionsCount;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 14;
        private const int MaxDomainObjects = 8;
        private const int MaxPortsCount = 3;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ldn LdnServer #0}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new UserServiceCreator(),  ServiceName.Encode("ldn:u"), LdnUMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SystemServiceCreator(),   ServiceName.Encode("ldn:s"), LdnSMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new MonitorServiceCreator(),  ServiceName.Encode("ldn:m"), LdnMMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 1, "Ldn LdnServer", _serverManager.ServiceRequests);
            
            _serverManager.ServiceRequests();

            foreach (KThread thread in extraThreads)
            {
                thread.HostThread.Join();
            }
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
