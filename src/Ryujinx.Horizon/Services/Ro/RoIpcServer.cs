using Ryujinx.Horizon.Sdk.Ro;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Ro
{
    sealed class RoIpcServer : IpcServer
    {
        private const int LdrRoMaxSessionsCount = 16;
        private const int Ro1MaxSessionsCount = 2;
        private const int RoDmntMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = LdrRoMaxSessionsCount + Ro1MaxSessionsCount + RoDmntMaxSessionsCount;

        private const int PointerBufferSize = 0x400;
        private const int MaxDomains = 36;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private RoServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ro RoServer}";
            
            _serverManager = new RoServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)RoPortIndex.LoaderRo, ServiceName.Encode("ldr:ro"),  LdrRoMaxSessionsCount);
            _serverManager.RegisterServer((int)RoPortIndex.Ro1,      ServiceName.Encode("ro:1"),    Ro1MaxSessionsCount);
            _serverManager.RegisterServer((int)RoPortIndex.RoDmnt,   ServiceName.Encode("ro:dmnt"), RoDmntMaxSessionsCount);
#pragma warning restore IDE0055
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
