using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Usb.Ds;
using Ryujinx.Horizon.Services.Usb.Hs;
using Ryujinx.Horizon.Services.Usb.Pd;
using Ryujinx.Horizon.Services.Usb.Pm;
using Ryujinx.Horizon.Services.Usb.Qdb;

namespace Ryujinx.Horizon.Services.Usb
{
    sealed class UsbService : BootServiceBase, IService
    {
        public static int ServiceCount => 5;

        private static DsIpcServer _dsServer;
        private static HsIpcServer _hsServer;
        private static PdIpcServer _pdServer;
        private static PmIpcServer _pmServer;
        private static QdbIpcServer _qdbServer;
        
        protected override void Run()
        {
            _dsServer = IpcServer.Create<DsIpcServer>(this);
            _hsServer = IpcServer.Create<HsIpcServer>(this);
            _pdServer = IpcServer.Create<PdIpcServer>(this);
            _pmServer = IpcServer.Create<PmIpcServer>(this);
            _qdbServer = IpcServer.Create<QdbIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _dsServer.Stop();
            _hsServer.Stop();
            _pdServer.Stop();
            _pmServer.Stop();
            _qdbServer.Stop();
        }
    }
}
