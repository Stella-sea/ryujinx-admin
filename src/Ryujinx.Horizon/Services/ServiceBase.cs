using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sm;
using System;
using System.Threading;

namespace Ryujinx.Horizon.Services
{
    public abstract class ServiceBase
    {
        [field: ThreadStatic]
        public static ServiceBase CurrentService { get; set; }
        
        public Barrier DisposeBarrier;
        public Barrier ReadyBarrier;
        
        public HeapAllocator Allocator;
        public SmApi Sm;
        
        protected virtual void Run() {}
        protected virtual void Shutdown() {}

        protected virtual void SignalReady()
        {
            ServiceTable.SignalServiceReady();
        }

        public static void RunInternal<T>() where T : ServiceBase, IService, new()
        {
            string serviceName = typeof(T).Name;
            
            serviceName = serviceName.Replace("Service", " Service");
            
            Horizon.CurrentThread.HostThread.Name = $"{{{serviceName}}}";

            T service = new()
            {
                ReadyBarrier = new Barrier(T.ServiceCount + 1),
                DisposeBarrier = new Barrier(T.ServiceCount + 1),
                Allocator = new HeapAllocator(),
                Sm = new SmApi()
            };

            CurrentService = service;

            service.Sm.Initialize().AbortOnFailure();
            
            service.Run();
            
            service.ReadyBarrier.SignalAndWait();

            service.SignalReady();

            ServiceTable.ServiceShutdownEvent.WaitOne();
            
            service.Shutdown();
            
            service.DisposeBarrier.SignalAndWait();
            
            ServiceTable.SignalServiceClosed();

            if (service is IDisposable disposable)
            {
                disposable.Dispose();
            }
            
            service.Sm.Dispose();
            Horizon.GetCurrentProcess().Close();
            
            service.ReadyBarrier.Dispose();
            service.DisposeBarrier.Dispose();
        }
    }
}
