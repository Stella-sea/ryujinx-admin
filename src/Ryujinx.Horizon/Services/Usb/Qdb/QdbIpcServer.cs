using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Usb.Qdb.Ipc;

namespace Ryujinx.Horizon.Services.Usb.Qdb
{
    sealed class QdbIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 4;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 4;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Usb QdbServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);

            _serverManager.RegisterObjectForServer(new QdbManager(), ServiceName.Encode("usb:qdb"), MaxSessionsCount);  // 7.0.0+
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
