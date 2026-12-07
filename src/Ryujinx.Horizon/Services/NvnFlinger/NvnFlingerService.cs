using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.NvnFlinger
{
    public sealed class NvnFlingerService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 1;
        
        public static SurfaceFlinger SurfaceFlinger { get; private set; }

        private static NvnFlingerIpcServer _nvnFlingerServer;
        
        protected override void Run()
        {
            SurfaceFlinger = new SurfaceFlinger();
            
            _nvnFlingerServer = IpcServer.Create<NvnFlingerIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _nvnFlingerServer.Stop();
        }

        public void Dispose()
        {
            SurfaceFlinger.Dispose();
        }
    }
}
