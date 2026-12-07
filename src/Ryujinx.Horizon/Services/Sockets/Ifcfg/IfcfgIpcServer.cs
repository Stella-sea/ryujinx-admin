using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Sockets.Ifcfg.Ipc;

namespace Ryujinx.Horizon.Services.Sockets.Ifcfg
{
    public sealed class IfcfgIpcServer : ThreadedIpcServer
    {
        private const int IfcfgMaxSessionsCount = 4;
        private const int TotalMaxSessionsCount = IfcfgMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 4;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Sockets IfcfgServer #0}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new ServerInterface(), ServiceName.Encode("ifcfg"), IfcfgMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 2, "Sockets IfcfgServer", _serverManager.ServiceRequests);
            
            _serverManager.ServiceRequests();
            
            foreach (KThread thread in extraThreads)
            {
                thread.HostThread.Join();
            }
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
