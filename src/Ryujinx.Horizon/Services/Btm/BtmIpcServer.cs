using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Btm.Ipc;

namespace Ryujinx.Horizon.Services.Btm
{
    public sealed class BtmIpcServer : ThreadedIpcServer
    {
        private const int BtmMaxSessionsCount = 6;
        private const int TotalMaxSessionsCount = BtmMaxSessionsCount * 4;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 17;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 4;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Btm BtmServer #0}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new Ipc.Btm(),   ServiceName.Encode("btm"),     BtmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new BtmSystem(), ServiceName.Encode("btm:sys"), BtmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new BtmUser(),   ServiceName.Encode("btm:u"),   BtmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new BtmDebug(),  ServiceName.Encode("btm:dbg"), BtmMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            // BTM is weird... It spawns 3 threads: IpcServerA, IpcServerB and QuasiServer...
            // QuasiServer calls a different handler, but I can't tell what it is used for - LotP
            KThread[] extraThreads = SpawnExtraThreads(1, 1, "Btm BtmServer", _serverManager.ServiceRequests);
            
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
