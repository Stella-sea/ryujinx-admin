using Ryujinx.Horizon.Sdk.Err;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Glue.Ectx
{
    sealed class EctxIpcServer : IpcServer
    {
        private const int EctxWMaxSessionsCount = 16;
        private const int EctxRMaxSessionsCount = 3;
        private const int EctxAwMaxSessionsCount = 2;
        private const int MaxSessionsCount = EctxWMaxSessionsCount + EctxRMaxSessionsCount + EctxAwMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 21;
        private const int MaxDomainObjects = 39;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private EctxServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Glue EctxServer}";

            _serverManager = new EctxServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);
            
#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)EctxPortIndex.Writer,    ServiceName.Encode("ectx:w"),  EctxWMaxSessionsCount);
            _serverManager.RegisterServer((int)EctxPortIndex.Reader,    ServiceName.Encode("ectx:r"),  EctxRMaxSessionsCount);
            _serverManager.RegisterServer((int)EctxPortIndex.AppWriter, ServiceName.Encode("ectx:aw"), EctxAwMaxSessionsCount);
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
