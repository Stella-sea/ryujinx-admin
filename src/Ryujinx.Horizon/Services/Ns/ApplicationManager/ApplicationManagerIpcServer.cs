using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Services.Ns.ApplicationManager
{
    sealed class ApplicationManagerIpcServer : IpcServer
    {
        private const int NsVmMaxSessionsCount = 10;
        private const int NsAm2MaxSessionsCount = 10;
        private const int NsWebMaxSessionsCount = 10;
        private const int NsEcMaxSessionsCount = 10;
        private const int NsSwebMaxSessionsCount = 10;
        private const int NsRtMaxSessionsCount = 10;
        private const int NsRoMaxSessionsCount = 3;
        private const int NsRidMaxSessionsCount = 10;
        private const int NsDevMaxSessionsCount = 5;
        private const int MaxSessionsCount = 
            NsVmMaxSessionsCount + NsAm2MaxSessionsCount + NsWebMaxSessionsCount + NsEcMaxSessionsCount + NsSwebMaxSessionsCount
            + NsRtMaxSessionsCount + NsRoMaxSessionsCount + NsRidMaxSessionsCount + NsDevMaxSessionsCount;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 78;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 9;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Ns ApplicationManagerServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new Ipc.VulnerabilityManagerInterface(), ServiceName.Encode("ns:vm"),   NsVmMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:am2"),  NsAm2MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:web"),  NsWebMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:ec"),   NsEcMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:sweb"), NsSwebMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:rt"),   NsRtMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:ro"),   NsRoMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.ServiceGetterInterface(),     ServiceName.Encode("ns:rid"),  NsRidMaxSessionsCount);
            _serverManager.RegisterObjectForServer(new Ipc.DevelopInterface(),              ServiceName.Encode("ns:dev"),  NsDevMaxSessionsCount);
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
