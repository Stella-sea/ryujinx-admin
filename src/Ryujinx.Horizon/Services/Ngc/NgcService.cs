using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ngc.Ngc;
using Ryujinx.Horizon.Services.Ngc.Ngct;

namespace Ryujinx.Horizon.Services.Ngc
{
    sealed class NgcService : ServiceBase, IService
    {
        public static int ServiceCount => 2;

        private static NgcIpcServer _ngcServer;
        private static NgctIpcServer _ngctServer;
        
        protected override void Run()
        {
            _ngcServer = IpcServer.Create<NgcIpcServer>(this);
            _ngctServer = IpcServer.Create<NgctIpcServer>(this);

            // TODO: Notification thread, requires implementing OpenSystemDataUpdateEventNotifier on FS.
            // The notification thread seems to wait until the event returned by OpenSystemDataUpdateEventNotifier is signalled
            // in a loop. When it receives the signal, it calls ContentsReader.Reload and then waits for the next signal.
        }

        protected override void Shutdown()
        {
            _ngcServer.Stop();
            _ngctServer.Stop();
        }
    }
}
