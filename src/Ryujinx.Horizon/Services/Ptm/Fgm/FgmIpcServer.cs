using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ptm.Fgm.Ipc;

namespace Ryujinx.Horizon.Services.Ptm.Fgm
{
    sealed class FgmIpcServer : IpcServer
    {
        private const int FgmMaxSessionsCount = 30;
        private const int Fgm0MaxSessionsCount = 4;
        private const int Fgm9MaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = FgmMaxSessionsCount + Fgm0MaxSessionsCount + Fgm9MaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 48;
        private const int MaxDomainObjects = 64;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ptm FgmServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

            _serverManager.RegisterObjectForServer(new Session(), ServiceName.Encode("fgm"),   FgmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Session(), ServiceName.Encode("fgm:0"), Fgm0MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Session(), ServiceName.Encode("fgm:9"), Fgm9MaxSessionsCount);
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
