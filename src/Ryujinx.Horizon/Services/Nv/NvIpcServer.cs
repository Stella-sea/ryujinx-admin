using Ryujinx.Horizon.Sdk.Nvdrv;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Nv
{
    public sealed class NvIpcServer : ThreadedIpcServer
    {
        private const int NvdrvdbgMaxSessionsCount = 1;
        private const int NvgemCSessionsCount = 1;
        private const int NvgemCdMaxSessionsCount = 2;
        private const int NvdrvMaxSessionsCount = 30;
        private const int NvdrvAMaxSessionsCount = 30;
        private const int NvdrvSMaxSessionsCount = 30;
        private const int NvdrvTMaxSessionsCount = 30;
        private const int TotalMaxSessionsCount = NvdrvAMaxSessionsCount + NvdrvSMaxSessionsCount + NvdrvTMaxSessionsCount + NvdrvMaxSessionsCount + 
                                                  NvdrvdbgMaxSessionsCount + NvgemCSessionsCount + NvgemCdMaxSessionsCount;
        
        private const int PointerBufferSize = 0x8000;
        private const int MaxDomains = 15;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 7;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private NvServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Nv NvServer #0}";

            _serverManager = new NvServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)NvPortIndex.Debug,       ServiceName.Encode("nvdrvdbg"), NvdrvdbgMaxSessionsCount);
            _serverManager.RegisterServer((int)NvPortIndex.GemControl,  ServiceName.Encode("nvgem:c"),  NvgemCSessionsCount);
            _serverManager.RegisterServer((int)NvPortIndex.GemCoreDump, ServiceName.Encode("nvgem:cd"), NvgemCdMaxSessionsCount);
            _serverManager.RegisterServer((int)NvPortIndex.Application, ServiceName.Encode("nvdrv"),    NvdrvMaxSessionsCount);
            _serverManager.RegisterServer((int)NvPortIndex.Applet,      ServiceName.Encode("nvdrv:a"),  NvdrvAMaxSessionsCount);
            _serverManager.RegisterServer((int)NvPortIndex.System,      ServiceName.Encode("nvdrv:s"),  NvdrvSMaxSessionsCount);
            _serverManager.RegisterServer((int)NvPortIndex.Factory,     ServiceName.Encode("nvdrv:t"),  NvdrvTMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            // TODO: Support threading in GPU code
            // Current implementation causes memory corruption with threading
            
            //KThread[] extraThreads = SpawnExtraThreads(1, 4, "Nv NvServer", _serverManager.ServiceRequests);
            
            _serverManager.ServiceRequests();
            
            //foreach (KThread thread in extraThreads)
            //{
            //    thread.HostThread.Join();
            //}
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
