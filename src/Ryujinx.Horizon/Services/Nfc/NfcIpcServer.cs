using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Nfc.Ipc.Am;

namespace Ryujinx.Horizon.Services.Nfc
{
    public sealed class NfcIpcServer : ThreadedIpcServer
    {
        private const int NfcUserMaxSessionsCount = 4;
        private const int NfcSysMaxSessionsCount = 4;
        private const int NfpUserMaxSessionsCount = 4;
        private const int NfpSysMaxSessionsCount = 4;
        private const int NfpDbgMaxSessionsCount = 4;
        private const int NfcAmMaxSessionsCount = 1;
        private const int NfcMfUMaxSessionsCount = 4;
        private const int TotalMaxSessionsCount = NfcUserMaxSessionsCount + NfcSysMaxSessionsCount + NfpUserMaxSessionsCount + NfpSysMaxSessionsCount 
                                                  + NfpDbgMaxSessionsCount + NfcAmMaxSessionsCount + NfcMfUMaxSessionsCount;
        
        private const int PointerBufferSize = 0x1000;
        private const int MaxDomains = 37;
        private const int MaxDomainObjects = 10;
        private const int MaxPortsCount = 7;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Nfc NfcServer #0}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new Ipc.Nfc.UserManager(),    ServiceName.Encode("nfc:user"), NfcUserMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.Nfc.SystemManager(),  ServiceName.Encode("nfc:sys"),  NfcSysMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.Nfp.UserManager(),    ServiceName.Encode("nfp:user"), NfpUserMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.Nfp.SystemManager(),  ServiceName.Encode("nfp:sys"),  NfpSysMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.Nfp.DebugManager(),   ServiceName.Encode("nfp:dbg"),  NfpDbgMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new AmManager(),              ServiceName.Encode("nfc:am"),   NfcAmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.Mifare.UserManager(), ServiceName.Encode("nfc:mf:u"), NfcMfUMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            KThread[] extraThreads = SpawnExtraThreads(1, 3, "Nfc NfcServer", _serverManager.ServiceRequests);
            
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
