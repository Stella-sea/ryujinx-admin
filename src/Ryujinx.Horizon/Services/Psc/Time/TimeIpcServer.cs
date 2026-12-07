using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Types;
using Ryujinx.Horizon.Services.Psc.Time.Ipc;

namespace Ryujinx.Horizon.Services.Psc.Time
{
    sealed class TimeIpcServer : IpcServer
    {
        private const int TimeMMaxSessionsCount = 1;
        private const int TimeSuMaxSessionsCount = 6;
        private const int TimeAlMaxSessionsCount = 6;
        private const int TimeSMaxSessionsCount = 4;
        private const int TimePMaxSessionsCount = 1;
        private const int TotalMaxSessionsCount = TimeMMaxSessionsCount + TimeSuMaxSessionsCount + TimeAlMaxSessionsCount + TimeSMaxSessionsCount + TimePMaxSessionsCount;

        private const int PointerBufferSize = 0x200;
        private const int MaxDomains = 36;
        private const int MaxDomainObjects = 156;
        private const int MaxPortsCount = 5;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Psc TimeServer}";

            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, TotalMaxSessionsCount);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new TimeServiceManager(),                        ServiceName.Encode("time:m"),  TimeMMaxSessionsCount);  // 9.0.0+
            _serverManager.RegisterObjectForServer(new StaticService(TimePermissions.SystemUpdate), ServiceName.Encode("time:su"), TimeSuMaxSessionsCount); // 5.0.0+
            _serverManager.RegisterObjectForServer(new AlarmService(),                              ServiceName.Encode("time:al"), TimeAlMaxSessionsCount); // 9.0.0+
            _serverManager.RegisterObjectForServer(new StaticService(TimePermissions.System),       ServiceName.Encode("time:s"),  TimeSMaxSessionsCount);  // 9.0.0+
            _serverManager.RegisterObjectForServer(new PowerStateRequestHandler(),                  ServiceName.Encode("time:p"),  TimePMaxSessionsCount);  // 9.0.0+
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
