using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Settings
{
    sealed class SettingsService : BootServiceBase, IService
    {
        public static int ServiceCount => 1;
        
        private static SettingsIpcServer _settingsServer;
        
        protected override void Run()
        {
            _settingsServer = IpcServer.Create<SettingsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _settingsServer.Stop();
        }
    }
}
