using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Bcat.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Bcat.Bcat.Ipc;

namespace Ryujinx.Horizon.Services.Bcat.Bcat
{
    sealed class BcatIpcServer : ThreadedIpcServer
    {
        private const int MaxSessionsCount = 8;
        private const int TotalMaxSessionsCount = MaxSessionsCount * 4;

        private const int PointerBufferSize = 0x400;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 64;
        private const int MaxPortsCount = 4;
        
        private ServerManager _serverManager;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Bcat BcatServer #0}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ServiceCreator("bcat:a", BcatServicePermissionLevel.Admin),   ServiceName.Encode("bcat:a"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator("bcat:m", BcatServicePermissionLevel.Manager), ServiceName.Encode("bcat:m"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator("bcat:u", BcatServicePermissionLevel.User),    ServiceName.Encode("bcat:u"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ServiceCreator("bcat:s", BcatServicePermissionLevel.System),  ServiceName.Encode("bcat:s"), MaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 1, "Bcat BcatServer", _serverManager.ServiceRequests);
            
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
