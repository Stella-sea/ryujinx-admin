using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Ngc.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Ngc.Ngc.Ipc;

namespace Ryujinx.Horizon.Services.Ngc.Ngc
{
    sealed class NgcIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 4;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 4;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        private ProfanityFilter _profanityFilter;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ngc NgcServer}";

            _profanityFilter = new ProfanityFilter(Device.Current.System.FsClient);
            _profanityFilter.Initialize().AbortOnFailure();

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);

            _serverManager.RegisterObjectForServer(new Service(_profanityFilter), ServiceName.Encode("ngc:u"), MaxSessionsCount);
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
            _profanityFilter.Dispose();
        }
    }
}
