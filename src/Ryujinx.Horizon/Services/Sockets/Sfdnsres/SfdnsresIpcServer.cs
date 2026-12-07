using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Sockets.Sfdnsres.Ipc;

namespace Ryujinx.Horizon.Services.Sockets.Sfdnsres
{
    public sealed class SfdnsresIpcServer : ThreadedIpcServer
    {
        private const int SfdnsresMaxSessionsCount = 8;
        private const int DnsPrivMaxSessionsCount = 1;
        private const int TotalMaxSessionsCount = SfdnsresMaxSessionsCount + DnsPrivMaxSessionsCount;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 17;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Sockets ResolverServer #0}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new Resolver(),        ServiceName.Encode("sfdnsres"), SfdnsresMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new PrivateResolver(), ServiceName.Encode("dns:priv"), DnsPrivMaxSessionsCount);  // 18.0.0+
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 7, "Sockets ResolverServer", _serverManager.ServiceRequests);
            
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
