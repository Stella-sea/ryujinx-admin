using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Olsc
{
    sealed class OlscService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static OlscIpcServer _olscServer;
        
        protected override void Run()
        {
            _olscServer = IpcServer.Create<OlscIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _olscServer.Stop();
        }
    }
}
