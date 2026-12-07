using Ryujinx.Horizon.Sdk.Pm;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.ProcessManager
{
    sealed class ProcessManagerIpcServer : IpcServer
    {
        private const int PmShellMaxSessionsCount = 4;
        private const int PmDmntMaxSessionsCount = 2;
        private const int PmBmMaxSessionsCount = 9;
        private const int PmInfoMaxSessionsCount = 3;
        private const int TotalMaxSessionsCount = PmShellMaxSessionsCount + PmDmntMaxSessionsCount + PmBmMaxSessionsCount + PmInfoMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 18;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ProcessManagerServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{ProcessManager PmServer}";
            
            _serverManager = new ProcessManagerServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)PmPortIndex.Shell,        ServiceName.Encode("pm:shell"), PmShellMaxSessionsCount);
            _serverManager.RegisterServer((int)PmPortIndex.DebugMonitor, ServiceName.Encode("pm:dmnt"),  PmDmntMaxSessionsCount);
            _serverManager.RegisterServer((int)PmPortIndex.BootMode,     ServiceName.Encode("pm:bm"),    PmBmMaxSessionsCount);
            _serverManager.RegisterServer((int)PmPortIndex.Info,         ServiceName.Encode("pm:info"),  PmInfoMaxSessionsCount);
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
