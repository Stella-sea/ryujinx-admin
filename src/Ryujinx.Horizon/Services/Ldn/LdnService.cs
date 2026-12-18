using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ldn.Ldn;
using Ryujinx.Horizon.Services.Ldn.Lp2p;
using System;

namespace Ryujinx.Horizon.Services.Ldn
{
    sealed class LdnService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 2;
        
        private static LdnIpcServer _ldnServer;
        private static Lp2pIpcServer _lp2pServer;
        
        public static KProcess LdnProcess { get; private set; }
        
        protected override void Run()
        {
            LdnProcess = Horizon.GetCurrentProcess();
            
            _ldnServer = IpcServer.Create<LdnIpcServer>(this);
            _lp2pServer = IpcServer.Create<Lp2pIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _ldnServer.Stop(); 
            _lp2pServer.Stop();
        }

        public void Dispose()
        {
            LdnProcess = null;
        }
    }
}
