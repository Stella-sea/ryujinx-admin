using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Ssl;
using System;

namespace Ryujinx.Horizon.Services.Ssl
{
    sealed class SslService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 2;

        private static SslIpcServer _sslServer;
        private static SslForSystemIpcServer _sslForSystemServer;

        public static BuiltInCertificateManager BuiltInCertificateManager;
        
        protected override void Run()
        {
            BuiltInCertificateManager = new BuiltInCertificateManager();
            
            _sslServer = IpcServer.Create<SslIpcServer>(this);
            _sslForSystemServer = IpcServer.Create<SslForSystemIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _sslServer.Stop();
            _sslForSystemServer.Stop();
        }

        public void Dispose()
        {
            BuiltInCertificateManager = null;
        }
    }
}
