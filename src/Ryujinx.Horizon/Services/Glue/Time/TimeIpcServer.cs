using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Types;
using Ryujinx.Horizon.Services.Glue.Time.Ipc;

namespace Ryujinx.Horizon.Services.Glue.Time
{
    sealed class TimeIpcServer : IpcServer
    {
        private const int TimeUMaxSessionsCount = 22;
        private const int TimeAMaxSessionsCount = 4;
        private const int TimeRMaxSessionsCount = 2;
        private const int TotalMaxSessionsCount = TimeUMaxSessionsCount + TimeAMaxSessionsCount + TimeRMaxSessionsCount;

        private const int PointerBufferSize = 0x200;
        private const int MaxDomains = 56;
        private const int MaxDomainObjects = 84;
        private const int MaxPortsCount = 5;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);

        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Glue TimeServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);
            
            using TimeManagerApi tm = new();

#pragma warning disable IDE0055 // Disable formatting
            tm.GetPscStaticService(out int staticServiceUserHandle,   TimePermissions.User);
            tm.GetPscStaticService(out int staticServiceAdminHandle,  TimePermissions.Admin);
            tm.GetPscStaticService(out int staticServiceRepairHandle, TimePermissions.Repair);

            _serverManager.RegisterObjectForServer(new StaticService(staticServiceUserHandle, TimePermissions.User),     ServiceName.Encode("time:u"), TimeUMaxSessionsCount);  // 9.0.0+
            _serverManager.RegisterObjectForServer(new StaticService(staticServiceAdminHandle, TimePermissions.Admin),   ServiceName.Encode("time:a"), TimeAMaxSessionsCount);  // 9.0.0+
            _serverManager.RegisterObjectForServer(new StaticService(staticServiceRepairHandle, TimePermissions.Repair), ServiceName.Encode("time:r"),  TimeRMaxSessionsCount); // 9.0.0+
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
