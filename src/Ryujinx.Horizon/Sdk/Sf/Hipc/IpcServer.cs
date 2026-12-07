using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services;

namespace Ryujinx.Horizon.Sdk.Sf.Hipc
{
    public abstract class IpcServer
    {
        private ServiceBase _service;
        protected HeapAllocator Allocator;
        protected SmApi Sm;
        
        protected abstract void Initialize();
        protected abstract void ServiceRequests();
        public abstract void Stop();
        protected abstract void Close();

        private void Main()
        {
            ServiceBase.CurrentService = _service;
            
            Initialize();
            
            _service.ReadyBarrier.SignalAndWait();

            ServiceRequests();
            
            Close();

            _service.DisposeBarrier.SignalAndWait();
        }

        public static T Create<T>(ServiceBase service) where T : IpcServer, new()
        {
            T server = new()
            {
                _service = service,
                Allocator = service.Allocator, 
                Sm = service.Sm,
            };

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
                server.Main);

            thread.Run();
            
            return server;
        }
    }
}
