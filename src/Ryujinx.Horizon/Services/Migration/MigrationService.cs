using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Migration
{
    public sealed class MigrationService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static MigrationIpcServer _migrationServer;

        protected override void Run()
        {
            _migrationServer = IpcServer.Create<MigrationIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _migrationServer.Stop();
        }
    }
}
