using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Usb.Hs;

namespace Ryujinx.Horizon.Services.Usb.Hs
{
    sealed class HsIpcServer : ThreadedIpcServer
    {
        private const int UsbHsMaxSessionsCount = 20;
        private const int UsbHsAMaxSessionsCount = 3;
        private const int TotalMaxSessionsCount = UsbHsMaxSessionsCount + UsbHsAMaxSessionsCount;

        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 23;
        private const int MaxDomainObjects = 0x100;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private HsServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Usb QdbServer #0}";

            _serverManager = new HsServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)HsPortIndex.User,  ServiceName.Encode("usb:hs"),   UsbHsMaxSessionsCount);
            _serverManager.RegisterServer((int)HsPortIndex.Admin, ServiceName.Encode("usb:hs:a"), UsbHsAMaxSessionsCount);  // 7.0.0+
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 1, "Usb QdbServer", _serverManager.ServiceRequests);
            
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
