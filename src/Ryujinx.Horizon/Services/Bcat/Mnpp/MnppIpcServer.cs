using Ryujinx.Horizon.Sdk.Mnpp;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Bcat.Mnpp
{
    sealed class MnppIpcServer : IpcServer
    {
        private const int MnppAppMaxSessionsCount = 1;
        private const int MnppSysMaxSessionsCount = 4;
        private const int MnppWebMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = MnppAppMaxSessionsCount + MnppSysMaxSessionsCount + MnppWebMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 7;
        private const int MaxDomainObjects = 16;
        private const int MaxPortsCount = 3;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);

        private MnppServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Bcat MnppServer}";
            
            _serverManager = new MnppServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterServer((int)MnppPortIndex.Application, ServiceName.Encode("mnpp:app"), MnppAppMaxSessionsCount);
            _serverManager.RegisterServer((int)MnppPortIndex.System,      ServiceName.Encode("mnpp:sys"), MnppSysMaxSessionsCount);
            _serverManager.RegisterServer((int)MnppPortIndex.Web,         ServiceName.Encode("mnpp:web"), MnppWebMaxSessionsCount);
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
