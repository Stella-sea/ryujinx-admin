using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Jpegdec
{
    public sealed class JpegdecService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static JpegdecIpcServer _jpegdecServer;

        protected override void Run()
        {
            _jpegdecServer = IpcServer.Create<JpegdecIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _jpegdecServer.Stop();
        }
    }
}
