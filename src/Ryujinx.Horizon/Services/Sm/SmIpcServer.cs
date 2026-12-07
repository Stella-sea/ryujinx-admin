using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Sdk.Sm.Types;
using System.Threading;

namespace Ryujinx.Horizon.Services.Sm
{
    public class SmIpcServer
    {
        private const int SmMaxSessionsCount = 69;
        private const int SmmMaxSessionsCount = 1;
        private const int SmTotalMaxSessionsCount = SmMaxSessionsCount + SmmMaxSessionsCount;

        private const int MaxPortsCount = 2;

        private SmServerManager _serverManager;

        private readonly ServiceManager _serviceManager = new();

        private void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Sm SmServer}";
            
            Syscall.ManageNamedPort(out int smHandle, "sm:", SmMaxSessionsCount).AbortOnFailure();

            _serverManager = new SmServerManager(_serviceManager, null, null, MaxPortsCount, ManagerOptions.Default, SmTotalMaxSessionsCount);

            _serverManager.RegisterServer((int)SmPortIndex.User, smHandle);
            _serviceManager.RegisterServiceForSelf(out int smmHandle, ServiceName.Encode("sm:m"), SmmMaxSessionsCount).AbortOnFailure();
            _serverManager.RegisterServer((int)SmPortIndex.Manager, smmHandle);
        }
        
        public void Stop()
        {
            _serverManager.RequestStopProcessing();
        }

        internal static SmIpcServer Create(AutoResetEvent readyEvent, AutoResetEvent disposeEvent)
        {
            SmIpcServer server = new();

            KThread thread = new();

            KProcess process = Horizon.GetCurrentProcess();
            
            thread.Initialize(
                0,
                0,
                0,
                44,
                process.DefaultCpuCore,
                process,
                ThreadType.User,
                () =>
                {
                    server.Initialize();
            
                    readyEvent.Set();

                    server._serverManager.ServiceRequests();
            
                    server._serverManager.Dispose();

                    disposeEvent.Set();
                });

            thread.Run();
            
            return server;
        }
    }
}
