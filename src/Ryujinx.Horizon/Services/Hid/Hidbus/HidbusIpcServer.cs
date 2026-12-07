using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Hid.Hidbus.Ipc;

namespace Ryujinx.Horizon.Services.Hid.Hidbus
{
    public sealed class HidbusIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 100;
        
        private const int PointerBufferSize = 0x200;
        private const int MaxDomains = 100;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Hid HidbusServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
            _serverManager.RegisterObjectForServer(new HidbusServer(), ServiceName.Encode("hidbus"), MaxSessionsCount);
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
