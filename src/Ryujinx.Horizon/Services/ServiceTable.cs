using Ryujinx.Horizon.Services.Account;
using Ryujinx.Horizon.Services.AppletManager;
using Ryujinx.Horizon.Services.Audio;
using Ryujinx.Horizon.Services.Bcat;
using Ryujinx.Horizon.Services.Bluetooth;
using Ryujinx.Horizon.Services.Btm;
using Ryujinx.Horizon.Services.Capmtp;
using Ryujinx.Horizon.Services.Capture;
using Ryujinx.Horizon.Services.Display;
using Ryujinx.Horizon.Services.Erpt;
using Ryujinx.Horizon.Services.Ethernet;
using Ryujinx.Horizon.Services.ETicket;
using Ryujinx.Horizon.Services.Eupld;
using Ryujinx.Horizon.Services.Fatal;
using Ryujinx.Horizon.Services.Filesystem;
using Ryujinx.Horizon.Services.Friends;
using Ryujinx.Horizon.Services.Glue;
using Ryujinx.Horizon.Services.Grc;
using Ryujinx.Horizon.Services.Hid;
using Ryujinx.Horizon.Services.Jpegdec;
using Ryujinx.Horizon.Services.Ldn;
using Ryujinx.Horizon.Services.Loader;
using Ryujinx.Horizon.Services.LogManager;
using Ryujinx.Horizon.Services.Migration;
using Ryujinx.Horizon.Services.Ncm;
using Ryujinx.Horizon.Services.NetworkInterface;
using Ryujinx.Horizon.Services.Nfc;
using Ryujinx.Horizon.Services.Ngc;
using Ryujinx.Horizon.Services.Nim;
using Ryujinx.Horizon.Services.Npns;
using Ryujinx.Horizon.Services.Ns;
using Ryujinx.Horizon.Services.Nv;
using Ryujinx.Horizon.Services.NvnFlinger;
using Ryujinx.Horizon.Services.Olsc;
using Ryujinx.Horizon.Services.Omm;
using Ryujinx.Horizon.Services.Pcie;
using Ryujinx.Horizon.Services.Pctl;
using Ryujinx.Horizon.Services.Pcv;
using Ryujinx.Horizon.Services.Pgl;
using Ryujinx.Horizon.Services.ProcessManager;
using Ryujinx.Horizon.Services.Psc;
using Ryujinx.Horizon.Services.Ptm;
using Ryujinx.Horizon.Services.Ro;
using Ryujinx.Horizon.Services.Settings;
using Ryujinx.Horizon.Services.SharedDatabase;
using Ryujinx.Horizon.Services.Sm;
using Ryujinx.Horizon.Services.Sockets;
using Ryujinx.Horizon.Services.Spl;
using Ryujinx.Horizon.Services.Ssl;
using Ryujinx.Horizon.Services.Usb;
using Ryujinx.Horizon.Services.Wlan;
using System.Collections.Generic;
using System.Threading;

namespace Ryujinx.Horizon.Services
{
    public static class ServiceTable
    {
        private static readonly ManualResetEvent _smReadyEvent = new(false);
        private static CountdownEvent _kernelServicesReadyEvent;
        private static CountdownEvent _bootServicesReadyEvent;
        private static CountdownEvent _servicesReadyEvent;
        private static CountdownEvent _servicesClosedEvent;
        public static readonly ManualResetEvent ServiceShutdownEvent = new(false);
        
        private static readonly List<ServiceEntry> _kernelEntries = [];
        private static readonly List<ServiceEntry> _bootEntries = [];
        private static readonly List<ServiceEntry> _commonEntries = [];
        private static readonly ServiceEntry _sm = new (SmService.Run, nameof(SmService));

        private static void FetchEntries()
        {
            void RegisterKernelService<T>() where T : ServiceBase, IService, new()
            {
                _kernelEntries.Add(new ServiceEntry(T.RunInternal<T>, typeof(T).Name));
            }
            
            void RegisterBootService<T>() where T : ServiceBase, IService, new()
            {
                _bootEntries.Add(new ServiceEntry(T.RunInternal<T>, typeof(T).Name));
            }
            
            void RegisterService<T>() where T : ServiceBase, IService, new()
            {
                _commonEntries.Add(new ServiceEntry(T.RunInternal<T>, typeof(T).Name));
            }
            
            // SM service
            // sm (manually registered)
            
            // Kernel services
            // boot (as we emulate the hardware we don't need this service)
            RegisterKernelService<FsService>();
            RegisterKernelService<LoaderService>();
            RegisterKernelService<NcmService>();
            RegisterKernelService<ProcessManagerService>();
            RegisterKernelService<SplService>();
            
            // Prioritized services
            RegisterBootService<PscService>();
            RegisterBootService<SettingsService>();
            RegisterBootService<UsbService>();
            RegisterBootService<PcieService>();
            // bus (as we emulate the hardware we don't need this service)
            RegisterBootService<PcvService>();
            // tma (not on retail)

            // Other services
            RegisterService<OmmService>();
            RegisterService<AmService>();
            RegisterService<NvService>();
            RegisterService<NvnFlingerService>();
            RegisterService<DisplayService>();
            RegisterService<PglService>();
            RegisterService<NsService>();
            RegisterService<LmService>();
            RegisterService<PtmService>();
            RegisterService<HidService>();
            RegisterService<AudioService>();
            RegisterService<WlanService>();
            RegisterService<BluetoothService>();
            RegisterService<SocketsService>();
            RegisterService<EthernetService>();
            RegisterService<NifmService>();
            RegisterService<LdnService>();
            RegisterService<AccountService>();
            RegisterService<NfcService>();
            RegisterService<JpegdecService>();
            RegisterService<CaptureService>();
            RegisterService<CapmtpService>();
            RegisterService<SslService>();
            RegisterService<NimService>();
            RegisterService<ErptService>();
            RegisterService<ETicketService>();
            RegisterService<PctlService>();
            RegisterService<BtmService>();
            RegisterService<GlueService>();
            // eclct (as we have no interest in logging errors to Nintendo we don't need this service)
            RegisterService<NpnsService>();
            RegisterService<FatalService>();
            RegisterService<RoService>();
            RegisterService<SharedDatabaseService>();
            RegisterService<MigrationService>();
            RegisterService<GrcService>();
            RegisterService<OlscService>();
            RegisterService<NgcService>();
            RegisterService<FriendsService>();
            RegisterService<BcatService>();
            RegisterService<EupldService>();
            
            _smReadyEvent.Reset();
            _kernelServicesReadyEvent = new CountdownEvent(_kernelEntries.Count);
            _bootServicesReadyEvent = new CountdownEvent(_bootEntries.Count);
            _servicesReadyEvent = new CountdownEvent(_commonEntries.Count);
            _servicesClosedEvent = new CountdownEvent(_kernelEntries.Count + _bootEntries.Count + _commonEntries.Count);
        }

        static public (ServiceEntry sm, IEnumerable<ServiceEntry> kernel, IEnumerable<ServiceEntry> boot, IEnumerable<ServiceEntry> common) GetServices()
        {
            if (_commonEntries.Count == 0)
            {
                FetchEntries();
            }
            
            _kernelServicesReadyEvent.Reset();
            _bootServicesReadyEvent.Reset();
            _servicesReadyEvent.Reset();
            _servicesClosedEvent.Reset();

            return (_sm, _kernelEntries, _bootEntries, _commonEntries);
        }

        internal static void SignalSmReady()
        {
            _smReadyEvent.Set();
        }
        
        internal static void SignalKernelServiceReady()
        {
            _kernelServicesReadyEvent.Signal();
        }
        
        internal static void SignalBootServiceReady()
        {
            _bootServicesReadyEvent.Signal();
        }
        
        internal static void SignalServiceReady()
        {
            _servicesReadyEvent.Signal();
        }
        
        internal static void SignalServiceClosed()
        {
            _servicesClosedEvent.Signal();
        }
        
        public static void WaitSmReady()
        {
            _smReadyEvent.WaitOne();
        }

        public static void WaitKernelServicesReady()
        {
            _kernelServicesReadyEvent.Wait();
        }
        
        public static void WaitBootServicesReady()
        {
            _bootServicesReadyEvent.Wait();
        }
        
        public static void WaitServicesReady()
        {
            _servicesReadyEvent.Wait();
        }
        
        public static void WaitServicesClosed()
        {
            _servicesClosedEvent.Wait();
        }
    }
}
