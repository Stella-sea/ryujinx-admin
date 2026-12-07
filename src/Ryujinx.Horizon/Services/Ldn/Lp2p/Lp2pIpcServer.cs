using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ldn.Lp2p.Ipc;

namespace Ryujinx.Horizon.Services.Ldn.Lp2p
{
    public sealed class Lp2pIpcServer : ThreadedIpcServer
    {
        private const int Lp2pAppMaxSessionsCount = 4;
        private const int Lp2pSysMaxSessionsCount = 4;
        private const int Lp2pMMaxSessionsCount = 3;
        private const int TotalMaxSessionsCount = Lp2pAppMaxSessionsCount + Lp2pSysMaxSessionsCount + Lp2pMMaxSessionsCount;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 11;
        private const int MaxDomainObjects = 3;
        private const int MaxPortsCount = 3;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ldn Lp2pServer #0}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new SfServiceCreator(),        ServiceName.Encode("lp2p:app"), Lp2pAppMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SfServiceCreator(),        ServiceName.Encode("lp2p:sys"), Lp2pSysMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SfMonitorServiceCreator(), ServiceName.Encode("lp2p:m"),   Lp2pMMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 1, "Ldn Lp2pServer", _serverManager.ServiceRequests);
            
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
