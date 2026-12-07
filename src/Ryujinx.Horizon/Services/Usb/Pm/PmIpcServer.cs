using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Usb.Pm;

namespace Ryujinx.Horizon.Services.Usb.Pm
{
    sealed class PmIpcServer : IpcServer
    {
        private const int UsbObsvMaxSessionsCount = 2;
        private const int UsbPmMaxSessionsCount = 5;
        private const int TotalMaxSessionsCount = UsbObsvMaxSessionsCount + UsbPmMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 7;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 2;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private PmServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Usb PmServer}";

            _serverManager = new PmServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)PmPortIndex.Pm,   ServiceName.Encode("usb:pm"),   UsbPmMaxSessionsCount);
            _serverManager.RegisterServer((int)PmPortIndex.Obsv, ServiceName.Encode("usb:obsv"), UsbObsvMaxSessionsCount); // 8.0.0+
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
