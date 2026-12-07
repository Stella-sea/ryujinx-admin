using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Pcv.Bpc;
using Ryujinx.Horizon.Services.Pcv.Clkrst;
using Ryujinx.Horizon.Services.Pcv.Pcv;
using Ryujinx.Horizon.Services.Pcv.Rgltr;
using Ryujinx.Horizon.Services.Pcv.Rtc;

namespace Ryujinx.Horizon.Services.Pcv
{
    sealed class PcvService : BootServiceBase, IService
    {
        public static int ServiceCount => 7;
        
        private static BpcIpcServer _bpcServer;
        private static ClkrstIpcServer _clkrstServer;
        private static ClkrstAIpcServer _clkrstAServer;
        private static ClkrstIIpcServer _clkrstIServer;
        private static PcvIpcServer _pcvServer;
        private static RegulatorIpcServer _regulatorServer;
        private static RtcIpcServer _rtcServer;
        
        protected override void Run()
        {
            _bpcServer = IpcServer.Create<BpcIpcServer>(this);
            _clkrstServer = IpcServer.Create<ClkrstIpcServer>(this);
            _clkrstAServer = IpcServer.Create<ClkrstAIpcServer>(this);
            _clkrstIServer = IpcServer.Create<ClkrstIIpcServer>(this);
            _pcvServer = IpcServer.Create<PcvIpcServer>(this);
            _regulatorServer = IpcServer.Create<RegulatorIpcServer>(this);
            _rtcServer = IpcServer.Create<RtcIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _bpcServer.Stop();
            _clkrstServer.Stop();
            _clkrstAServer.Stop();
            _clkrstIServer.Stop();
            _pcvServer.Stop();
            _regulatorServer.Stop();
            _rtcServer.Stop();
        }
    }
}
