using Ryujinx.Horizon.Sdk.Ldr;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Loader
{
    sealed class LoaderIpcServer : IpcServer
    {
        private const int LdrPmMaxSessionsCount = 1;
        private const int LdrShelMaxSessionsCount = 3;
        private const int LdrDmntMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = LdrShelMaxSessionsCount + LdrDmntMaxSessionsCount + LdrPmMaxSessionsCount;

        private const int PointerBufferSize = 0x410;
        private const int MaxDomains = 6;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private LoaderServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Loader LoaderServer}";
            
            _serverManager = new LoaderServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)LoaderPortIndex.ProcessManager, ServiceName.Encode("ldr:pm"),   LdrPmMaxSessionsCount);
            _serverManager.RegisterServer((int)LoaderPortIndex.Shell,          ServiceName.Encode("ldr:shel"), LdrShelMaxSessionsCount);
            _serverManager.RegisterServer((int)LoaderPortIndex.DebugMonitor,   ServiceName.Encode("ldr:dmnt"), LdrDmntMaxSessionsCount);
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
