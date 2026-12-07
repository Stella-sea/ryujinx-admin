using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Socket;

namespace Ryujinx.Horizon.Services.Sockets.Bsd
{
    public sealed class BsdIpcServer : ThreadedIpcServer
    {
        private const int BsdAMaxSessionsCount = 23;
        private const int BsdUMaxSessionsCount = 15;
        private const int BsdSMaxSessionsCount = 0x126;
        private const int TotalMaxSessionsCount = BsdAMaxSessionsCount + BsdUMaxSessionsCount;
        private const int SystemTotalMaxSessionsCount = BsdSMaxSessionsCount;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 38;
        private const int MaxDomainObjects = 4;
        private const int MaxPortsCount = 2;
        
        private const int SystemPointerBufferSize = 0x1000;
        private const int SystemMaxDomains = 63;
        private const int SystemMaxDomainObjects = 16;
        private const int SystemMaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        private static readonly ManagerOptions _systemOptions = new(SystemPointerBufferSize, SystemMaxDomains, SystemMaxDomainObjects, false);
        
        private BsdServerManager _serverManager;
        private BsdServerManager _systemServerManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Sockets CoreStackServer #0}";

            _serverManager = new BsdServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount, false);
            _systemServerManager = new BsdServerManager(Allocator, Sm, SystemMaxPortsCount, _systemOptions, SystemTotalMaxSessionsCount, true);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)BsdPortIndex.Admin, ServiceName.Encode("bsd:a"), BsdAMaxSessionsCount);
            _serverManager.RegisterServer((int)BsdPortIndex.User, ServiceName.Encode("bsd:u"), BsdUMaxSessionsCount);
            _systemServerManager.RegisterServer((int)BsdPortIndex.User, ServiceName.Encode("bsd:s"), BsdSMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads1 = SpawnExtraThreads(1, 21, "Sockets CoreStackServer", _serverManager.ServiceRequests);
            KThread[] extraThreads2 = SpawnExtraThreads(22, 20, "Sockets CoreStackServer", _systemServerManager.ServiceRequests);
            
            _serverManager.ServiceRequests();
            
            foreach (KThread thread in extraThreads1)
            {
                thread.HostThread.Join();
            }
            
            foreach (KThread thread in extraThreads2)
            {
                thread.HostThread.Join();
            }
        }
        
        public override void Stop()
        {
            _serverManager.RequestStopProcessing();
            _systemServerManager.RequestStopProcessing();
        }

        protected override void Close()
        {
            _serverManager.Dispose();
            _systemServerManager.Dispose();
        }
    }
}
