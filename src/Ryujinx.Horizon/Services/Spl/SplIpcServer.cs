using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Spl.Ipc;

namespace Ryujinx.Horizon.Services.Spl
{
    public sealed class SplIpcServer : IpcServer
    {
        private const int SplMaxSessionsCount = 11;
        private const int CsrngMaxSessionsCount = 8;
        private const int SplMigMaxSessionsCount = 6;
        private const int SplFsMaxSessionsCount = 1;
        private const int SplSslMaxSessionsCount = 2;
        private const int SplEsSessionsCount = 2;
        private const int SplManuMaxSessionsCount = 1;
        private const int TotalMaxSessionsCount = SplMaxSessionsCount + CsrngMaxSessionsCount + SplMigMaxSessionsCount + SplFsMaxSessionsCount + 
                                                  SplSslMaxSessionsCount + SplEsSessionsCount + SplManuMaxSessionsCount;
        
        private const int PointerBufferSize = 0x800;
        private const int MaxDomains = 31;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 7;
        
        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        
        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Spl SplServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new GeneralInterface(), ServiceName.Encode("spl:"),     SplMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new RandomInterface(),  ServiceName.Encode("csrng"),    CsrngMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new CryptoInterface(),  ServiceName.Encode("spl:mig"),  SplMigMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new FsInterface(),      ServiceName.Encode("spl:fs"),   SplFsMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new SslInterface(),     ServiceName.Encode("spl:ssl"),  SplSslMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new EsInterface(),      ServiceName.Encode("spl:es"),   SplEsSessionsCount);
            _serverManager.RegisterObjectForServer(new ManuInterface(),    ServiceName.Encode("spl:manu"), SplManuMaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            _serverManager.ServiceRequests();
        }
        
        public override void Stop()
        {
            _serverManager.RequestStopProcessing();
        }

        protected override void Close()
        {
            _serverManager.Dispose();
        }
    }
}
