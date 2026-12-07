using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Sockets.Anif;
using Ryujinx.Horizon.Services.Sockets.Bsd;
using Ryujinx.Horizon.Services.Sockets.Ifcfg;
using Ryujinx.Horizon.Services.Sockets.Nsd;
using Ryujinx.Horizon.Services.Sockets.Sfdnsres;

namespace Ryujinx.Horizon.Services.Sockets
{
    sealed class SocketsService : ServiceBase, IService
    {
        public static int ServiceCount => 5;

        private static BsdIpcServer _bsdServer;
        private static IfcfgIpcServer _ifcfgServer;
        private static NsdIpcServer _nsdServer;
        private static SfdnsresIpcServer _sfdnsresServer;
        private static AnifIpcServer _anifServer;
        
        protected override void Run()
        {
            _bsdServer = IpcServer.Create<BsdIpcServer>(this);
            _ifcfgServer = IpcServer.Create<IfcfgIpcServer>(this);
            _nsdServer = IpcServer.Create<NsdIpcServer>(this);
            _sfdnsresServer = IpcServer.Create<SfdnsresIpcServer>(this);
            _anifServer = IpcServer.Create<AnifIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _bsdServer.Stop(); 
            _ifcfgServer.Stop();
            _nsdServer.Stop();
            _sfdnsresServer.Stop();
            _anifServer.Stop();
        }
    }
}
