using LibHac.Common;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Detail;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Glue.Arp.Ipc;

namespace Ryujinx.Horizon.Services.Glue.Arp
{
    public sealed class ArpIpcServer : IpcServer
    {
        private const int ArpRMaxSessionsCount = 24;
        private const int ArpWMaxSessionsCount = 8;
        private const int MaxSessionsCount = ArpRMaxSessionsCount + ArpWMaxSessionsCount;

        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 32;
        private const int MaxDomainObjects = 192;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        private ApplicationInstanceManager _applicationInstanceManager;

        public static IReader Reader { get; private set; }
        public static IWriter Writer { get; private set; }

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Glue ArpServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);

            _applicationInstanceManager = new ApplicationInstanceManager();

            Reader reader = new(_applicationInstanceManager);
            Reader = reader;

            Writer writer = new(_applicationInstanceManager);
            Writer = writer;
            
            SharedRef<LibHac.Arp.Impl.IReader> arpIReader = new(reader);
            LibHacHorizonManager.RyujinxClient.Sm.RegisterService(new LibHacIReaderServiceObject(ref arpIReader), "arp:r").ThrowIfFailure();
            
            _serverManager.RegisterObjectForServer(reader, ServiceName.Encode("arp:r"), ArpRMaxSessionsCount);
            _serverManager.RegisterObjectForServer(writer, ServiceName.Encode("arp:w"), ArpWMaxSessionsCount);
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
            Reader = null;
            Writer = null;
            LibHacHorizonManager.RyujinxClient.Sm.UnregisterService("arp:r").ThrowIfFailure();
            _applicationInstanceManager.Dispose();
            _serverManager.Dispose();
        }
    }
}
