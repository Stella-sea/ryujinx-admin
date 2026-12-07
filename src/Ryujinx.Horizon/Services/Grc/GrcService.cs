using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Grc
{
    public sealed class GrcService : ServiceBase, IService
    {
        public static int ServiceCount => 2;

        private static GrcIpcServer _grcServer;
        private static GrcRemoteVideoIpcServer _grcRemoteVideoIpcServer;

        protected override void Run()
        {
            _grcServer = IpcServer.Create<GrcIpcServer>(this);
            _grcRemoteVideoIpcServer = IpcServer.Create<GrcRemoteVideoIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _grcServer.Stop();
            _grcRemoteVideoIpcServer.Stop();
        }
    }
}
