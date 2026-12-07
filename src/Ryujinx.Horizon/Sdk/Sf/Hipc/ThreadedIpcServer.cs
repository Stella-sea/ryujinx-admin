using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Services;
using System.Threading;

namespace Ryujinx.Horizon.Sdk.Sf.Hipc
{
    public abstract class ThreadedIpcServer : IpcServer
    {
        protected static KThread[] SpawnExtraThreads(int startIndex, int count, string name, ThreadStart threadStart)
        {
            KProcess process = Horizon.GetCurrentProcess();
            ServiceBase service = ServiceBase.CurrentService;
            
            KThread[] threads = new KThread[count];

            for (int i = startIndex; i < startIndex + count; i++)
            {
                KThread thread = new();
                
                thread.Initialize(
                    0,
                    0,
                    0,
                    44,
                    process.DefaultCpuCore,
                    process,
                    ThreadType.User,
                    ThreadInit);
                
                // Names start at 1 since spawner thread is #0
                thread.HostThread.Name = $"{{{name} #{i}}}";

                thread.Run();
                
                threads[i - startIndex] = thread;
            }
            
            return threads;
            
            void ThreadInit()
            {
                ServiceBase.CurrentService = service;
                threadStart();
            }
        }
    }
}
