using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Friends
{
    sealed class FriendsIpcServer : ThreadedIpcServer
    {
        private const int MaxSessionsCount = 8;
        private const int TotalMaxSessionsCount = MaxSessionsCount * 5;

        private const int PointerBufferSize = 0xA00;
        private const int MaxDomains = 64;
        private const int MaxDomainObjects = 64;
        private const int MaxPortsCount = 5;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private FriendsServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Friends FriendsServer #0}";
            
            _serverManager = new FriendsServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)FriendsPortIndex.Admin,   ServiceName.Encode("friend:a"), MaxSessionsCount);
            _serverManager.RegisterServer((int)FriendsPortIndex.User,    ServiceName.Encode("friend:u"), MaxSessionsCount);
            _serverManager.RegisterServer((int)FriendsPortIndex.Viewer,  ServiceName.Encode("friend:v"), MaxSessionsCount);
            _serverManager.RegisterServer((int)FriendsPortIndex.Manager, ServiceName.Encode("friend:m"), MaxSessionsCount);
            _serverManager.RegisterServer((int)FriendsPortIndex.System,  ServiceName.Encode("friend:s"), MaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 3, "Friends FriendsServer", _serverManager.ServiceRequests);
            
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
