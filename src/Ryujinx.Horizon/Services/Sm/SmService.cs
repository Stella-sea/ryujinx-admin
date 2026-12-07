using System.Threading;

namespace Ryujinx.Horizon.Services.Sm
{
    static class SmService
    {
        public static void Run()
        {
            string serviceName = nameof(SmService);
            
            serviceName = serviceName.Replace("Service", " Service");
            
            Horizon.CurrentThread.HostThread.Name = $"{{{serviceName}}}";

            AutoResetEvent readyEvent = new(false);
            AutoResetEvent disposeEvent = new(false);
            
            SmIpcServer smServer = SmIpcServer.Create(readyEvent, disposeEvent);
            
            readyEvent.WaitOne();

            ServiceTable.SignalSmReady();

            ServiceTable.ServiceShutdownEvent.WaitOne();
            
            smServer.Stop();
            
            disposeEvent.WaitOne();
            
            Horizon.GetCurrentProcess().Close();
            
            readyEvent.Dispose();
            disposeEvent.Dispose();
        }
    }
}
