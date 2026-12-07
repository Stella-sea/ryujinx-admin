using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ptm.Apm;
using Ryujinx.Horizon.Services.Ptm.Fan;
using Ryujinx.Horizon.Services.Ptm.Fgm;
using Ryujinx.Horizon.Services.Ptm.Psm;
using Ryujinx.Horizon.Services.Ptm.Tc;
using Ryujinx.Horizon.Services.Ptm.Ts;

namespace Ryujinx.Horizon.Services.Ptm
{
    sealed class PtmService : ServiceBase, IService
    {
        public static int ServiceCount => 6;

        private static ApmIpcServer _apmServer;
        private static FanIpcServer _fanServer;
        private static FgmIpcServer _fgmServer;
        private static PsmIpcServer _psmServer;
        private static TcIpcServer _tcServer;
        private static TsIpcServer _tsServer;
        
        protected override void Run()
        {
            _apmServer = IpcServer.Create<ApmIpcServer>(this);
            _fanServer = IpcServer.Create<FanIpcServer>(this);
            _fgmServer = IpcServer.Create<FgmIpcServer>(this);
            _psmServer = IpcServer.Create<PsmIpcServer>(this);
            _tcServer = IpcServer.Create<TcIpcServer>(this);
            _tsServer = IpcServer.Create<TsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _apmServer.Stop();
            _fanServer.Stop();
            _fgmServer.Stop();
            _psmServer.Stop();
            _tcServer.Stop();
            _tsServer.Stop();
        }
    }
}
