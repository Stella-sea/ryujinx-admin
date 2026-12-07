using Ryujinx.Horizon.Sdk.Bgtc;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Glue.Bgtc
{
    sealed class BgtcIpcServer : IpcServer
    {
        private const int BgtcMaxSessionsCount = 40;
        private const int TotalMaxSessionsCount = BgtcMaxSessionsCount * 2;

        private const int PointerBufferSize = 0x100;
        private const int MaxDomains = 80;
        private const int MaxDomainObjects = 500;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private BgtcServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Glue BgtcServer}";

            _serverManager = new BgtcServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)BgtcPortIndex.Task,         ServiceName.Encode("bgtc:t"),  BgtcMaxSessionsCount);
            _serverManager.RegisterServer((int)BgtcPortIndex.StateControl, ServiceName.Encode("bgtc:sc"), BgtcMaxSessionsCount);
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
