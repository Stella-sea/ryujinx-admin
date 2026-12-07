using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Capture
{
    public sealed class CaptureService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 2;
        
        private static ApplicationIpcServer _applicationServer;
        private static SystemIpcServer _systemServer;
        
        public static CaptureManager CaptureManager { get; private set; }
        
        protected override void Run()
        {
            CaptureManager = new CaptureManager();
            
            _applicationServer = IpcServer.Create<ApplicationIpcServer>(this);
            _systemServer = IpcServer.Create<SystemIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _applicationServer.Stop();
            _systemServer.Stop();
        }

        public void Dispose()
        {
            CaptureManager = null;
        }
    }
}
