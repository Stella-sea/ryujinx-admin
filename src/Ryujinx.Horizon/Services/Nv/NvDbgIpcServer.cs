using Ryujinx.Horizon.Sdk.Nvdrv;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Nv
{
    public sealed class NvDbgIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 1;
        
        private const int PointerBufferSize = 0x8000;
        private const int MaxDomains = 15;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private NvDbgServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Nv NvDbgServer}";

            _serverManager = new NvDbgServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);

            _serverManager.RegisterServer((int)NvPortIndex.Debug, ServiceName.Encode("nvdbg:d"), MaxSessionsCount);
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
