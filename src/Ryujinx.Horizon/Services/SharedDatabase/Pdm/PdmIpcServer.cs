using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.SharedDatabase.Pdm.Ipc;

namespace Ryujinx.Horizon.Services.SharedDatabase.Pdm
{
    public sealed class PdmIpcServer : IpcServer
    {
        private const int PdbNtfyMaxSessionsCount = 5;
        private const int PdmQryMaxSessionsCount = 6;
        private const int TotalMaxSessionsCount = PdbNtfyMaxSessionsCount + PdmQryMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 11;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{SharedDatabase PdmServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);
            
#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new NotifyService(),   ServiceName.Encode("pdm:ntfy"), PdbNtfyMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new QueryService(), ServiceName.Encode("pdm:qry"), PdmQryMaxSessionsCount);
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
