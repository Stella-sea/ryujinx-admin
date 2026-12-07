using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.ETicket.Es;
using Ryujinx.Horizon.Services.ETicket.Ndrm;

namespace Ryujinx.Horizon.Services.ETicket
{
    sealed class ETicketService : ServiceBase, IService
    {
        public static int ServiceCount => 2;
        
        private static EsIpcServer _esServer;
        private static NdrmIpcServer _ndrmServer;
        
        protected override void Run()
        {
            _esServer = IpcServer.Create<EsIpcServer>(this);
            _ndrmServer = IpcServer.Create<NdrmIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _esServer.Stop();
            _ndrmServer.Stop();
        }
    }
}
