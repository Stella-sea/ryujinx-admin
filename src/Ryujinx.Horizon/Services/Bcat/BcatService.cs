using LibHac;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Bcat.Bcat;
using Ryujinx.Horizon.Services.Bcat.Mnpp;
using Ryujinx.Horizon.Services.Bcat.News;
using Ryujinx.Horizon.Services.Bcat.Prepo;

namespace Ryujinx.Horizon.Services.Bcat
{
    public sealed class BcatService : ServiceBase, IService
    {
        public static int ServiceCount => 4;

        private static BcatIpcServer _bcatServer;
        private static PrepoIpcServer _prepoServer;
        private static MnppIpcServer _mnppServer;
        private static NewsIpcServer _newsServer;
        
        public static HorizonClient BcatClient { get; set; }

        protected override void Run()
        {
            _bcatServer = IpcServer.Create<BcatIpcServer>(this);
            _prepoServer = IpcServer.Create<PrepoIpcServer>(this);
            _mnppServer = IpcServer.Create<MnppIpcServer>(this);
            _newsServer = IpcServer.Create<NewsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _bcatServer.Stop();
            _prepoServer.Stop();
            _mnppServer.Stop();
            _newsServer.Stop();
        }
    }
}
