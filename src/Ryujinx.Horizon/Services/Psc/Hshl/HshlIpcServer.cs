using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Psc.Hshl.Ipc;

namespace Ryujinx.Horizon.Services.Psc.Hshl
{
    sealed class HshlIpcServer : IpcServer
    {
        private const int HshlSetMaxSessionsCount = 6;
        private const int HshlSysMaxSessionsCount = 10;
        private const int TotalMaxSessionsCount = HshlSetMaxSessionsCount + HshlSysMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 32;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Psc HshlServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new SetterManager(), ServiceName.Encode("hshl:set"), HshlSetMaxSessionsCount); // 11.0.0+
            _serverManager.RegisterObjectForServer(new Manager(),       ServiceName.Encode("hshl:sys"), HshlSysMaxSessionsCount); // 11.0.0+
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
