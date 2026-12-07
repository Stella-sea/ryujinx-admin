using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Usb.Pd.Ipc;

namespace Ryujinx.Horizon.Services.Usb.Pd
{
    public sealed class PdIpcServer : ThreadedIpcServer
    {
        private const int UsbPdMaxSessionsCount = 6;
        private const int UsbPdCMaxSessionsCount = 4;
        
        private const int PointerBufferSize = 0;
        private const int MaxDomains = 30;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;
        
        private const int CradlePointerBufferSize = 0;
        private const int CradleMaxDomains = 30;
        private const int CradleMaxDomainObjects = 0;
        private const int CradleMaxPortsCount = 1;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        private static readonly ManagerOptions _systemOptions = new(CradlePointerBufferSize, CradleMaxDomains, CradleMaxDomainObjects, false);
        
        private ServerManager _serverManager;
        private ServerManager _cradleServerManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Usb PdServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, UsbPdMaxSessionsCount);
            _cradleServerManager = new ServerManager(Allocator, Sm, CradleMaxPortsCount, _systemOptions, UsbPdCMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new PdManager(),             ServiceName.Encode("usb:pd"),   UsbPdMaxSessionsCount);
            _cradleServerManager.RegisterObjectForServer(new PdCradleManager(), ServiceName.Encode("usb:pd:c"), UsbPdCMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KProcess process = Horizon.GetCurrentProcess();
            
            KThread cradleThread = new();
                
            cradleThread.Initialize(
                0,
                0,
                0,
                44,
                process.DefaultCpuCore,
                process,
                ThreadType.User,
                _cradleServerManager.ServiceRequests);
            
            cradleThread.HostThread.Name = "{Usb PdCradleServer}";

            cradleThread.Run();
            
            _serverManager.ServiceRequests();
            
            cradleThread.HostThread.Join();
        }
        
        public override void Stop()
        {
            _serverManager.RequestStopProcessing();
            _cradleServerManager.RequestStopProcessing();
        }

        protected override void Close()
        {
            _serverManager.Dispose();
            _cradleServerManager.Dispose();
        }
    }
}
