using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Erpt.Erpt;
using Ryujinx.Horizon.Services.Erpt.Sprofile;

namespace Ryujinx.Horizon.Services.Erpt
{
    sealed class ErptService : ServiceBase, IService
    {
        public static int ServiceCount => 2;
        
        private static ErptIpcServer _erptServer;
        private static SprofIpcServer _sprofileServer;
        
        protected override void Run()
        {
            _erptServer = IpcServer.Create<ErptIpcServer>(this);
            _sprofileServer = IpcServer.Create<SprofIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _erptServer.Stop();
            _sprofileServer.Stop();
        }
    }
}
