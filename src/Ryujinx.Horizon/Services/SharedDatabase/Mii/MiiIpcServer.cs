using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.SharedDatabase.Mii.Ipc;

namespace Ryujinx.Horizon.Services.SharedDatabase.Mii
{
    public sealed class MiiIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 5;
        private const int TotalMaxSessionsCount = MaxSessionsCount  * 3;
        
        private const int PointerBufferSize = 0x80;
        private const int MaxDomains = 30;
        private const int MaxDomainObjects = 30;
        private const int MaxPortsCount = 3;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{SharedDatabase MiiServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);
            
#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new StaticService(isSystem: false), ServiceName.Encode("mii:u"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new StaticService(isSystem: true),  ServiceName.Encode("mii:e"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new ImageDatabaseService(),         ServiceName.Encode("miimg"), MaxSessionsCount);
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
