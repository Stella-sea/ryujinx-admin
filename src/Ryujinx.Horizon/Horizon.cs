using ARMeilleure.Translation;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel;
using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostCtrl.Types;
using Ryujinx.Horizon.Sdk.Prepo.Types;
using Ryujinx.Horizon.Services;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace Ryujinx.Horizon
{
    public class Horizon : IDisposable
    {
        public const long PrivilegedProcessLowestId = 1;
        public const long PrivilegedProcessHighestId = 8;
        public const bool EnableVersionChecks = false;
        
        private ulong _kipId;
        private ulong _processId;
        private ulong _threadUid;
        
        internal static void HandlePlayReport(PlayReport report) =>
            new Thread(() => PlayReport?.Invoke(report))
            {
                Name = "HLE.PlayReportEvent",
                IsBackground = true,
                Priority = ThreadPriority.AboveNormal
            }.Start();

        private Action<string> CrashEmulation { get; set; }

        public static event Action<PlayReport> PlayReport;
        
        public Func<IProcessDebugger> ProcessDebuggerFactory { get; private set; }
        public Func<IDebuggableProcess> DebuggableProcessFactory { get; private set; }
        
        public KResourceLimit ResourceLimit { get; private set; }
        
        public KScheduler[] Schedulers { get; private set; }
        
        public KPriorityQueue PriorityQueue { get; private set; }
        
        public KContextIdManager ContextIdManager { get; private set; }
        
        public ConcurrentDictionary<ulong, KProcess> Processes { get; private set; }
        
        public KMemoryManager MemoryManager { get; private set; }
        
        public KMemoryBlockSlabManager LargeMemoryBlockSlabManager { get; private set; }
        
        public KMemoryBlockSlabManager SmallMemoryBlockSlabManager { get; private set; }
        
        public KSlabHeap UserSlabHeapPages { get; private set; }
        
        public NvHostSyncpt HostSyncpoint { get; private set; }
        
        public int GlobalAccessLogMode { get; set; }
        
        public bool KernelInitialized { get; private set; }
        
        public bool Running { get; private set; }
        
        public HorizonConfig Config { get; private set; }
        
        public IFsClient FsClient { get; private set; }
        
        public SystemStateMgr State { get; private set; }
        
        // Thread Statics 

        [field: ThreadStatic]
        public static KThread CurrentThread { get; private set; }
        
        // For worker threads that aren't KThreads
        [field: ThreadStatic]
        public static KProcess CurrentProcessBackup { get; set; }

        public static KProcess GetCurrentProcess() =>  CurrentThread?.Owner ?? CurrentProcessBackup;

        public Horizon(
            HorizonConfig config,
            IFsClient fsClient,
            Func<IProcessDebugger> processDebuggerFactory, 
            Func<IDebuggableProcess> debuggableProcessFactory, 
            Action<string> crashEmulation)
        {
            Device.Current.System = this;
            
            ProcessDebuggerFactory = processDebuggerFactory;
            DebuggableProcessFactory = debuggableProcessFactory;
            CrashEmulation = crashEmulation;

            Config = config;
            FsClient = fsClient;
            
            // Note: with HLE of services, the only memory region that is used is Application,
            // so we can use the other ones for anything e.g. service shared memory.
            // In our case we use NV for all our services.
            MemoryManager = new(Device.Current.Config.MemoryConfiguration.KernelMemorySize, Device.Current.Config.MemoryConfiguration.KernelMemoryArrange);
            
            KScheduler.CpuCoresCount = Device.Current.CpuCoresCount;
            
            ResourceLimit = new KResourceLimit();
            
            KernelInit.InitializeResourceLimit(ResourceLimit, Device.Current.Config.MemoryConfiguration.KernelMemorySize);
            
            Device.CommitMemory(KernelConstants.UserSlabHeapBase - DramMemoryMap.DramBase, KernelConstants.UserSlabHeapSize);
            
            Schedulers = new KScheduler[KScheduler.CpuCoresCount];
            PriorityQueue = new KPriorityQueue();
            ContextIdManager = new KContextIdManager();
            
            for (int core = 0; core < KScheduler.CpuCoresCount; core++)
            {
                Schedulers[core] = new KScheduler(core);
            }
            
            Processes = new ConcurrentDictionary<ulong, KProcess>();
            
            _kipId = KernelConstants.InitialKipId;
            _processId = KernelConstants.InitialProcessId;
            
            LargeMemoryBlockSlabManager = new KMemoryBlockSlabManager(KernelConstants.MemoryBlockAllocatorSize * 2);
            SmallMemoryBlockSlabManager = new KMemoryBlockSlabManager(KernelConstants.MemoryBlockAllocatorSize);
            
            UserSlabHeapPages = new KSlabHeap(
                KernelConstants.UserSlabHeapBase,
                KernelConstants.UserSlabHeapItemSize,
                KernelConstants.UserSlabHeapSize);
            
            StartPreemptionThread();
            
            KernelInitialized = true;

            Running = true;
            
            State = new SystemStateMgr();
            
            HostSyncpoint = new NvHostSyncpt();
            
            Device.Current.SetVolume(Config.AudioVolume);

            GlobalAccessLogMode = 0;
        }
        
        internal static void RegisterThread(
            KThread thread)
        {
            CurrentThread = thread;
        }
        
        private static void StartPreemptionThread()
        {
            void PreemptionThreadStart()
            {
                KScheduler.PreemptionThreadLoop();
            }

            new Thread(PreemptionThreadStart) { Name = "HLE.PreemptionThread" }.Start();
        }

        public KProcess GetProcessByPid(ulong pid) => Processes.GetValueOrDefault(pid);
        
        public ulong NewKipId()
        {
            return Interlocked.Increment(ref _kipId) - 1;
        }

        public ulong NewProcessId()
        {
            return Interlocked.Increment(ref _processId) - 1;
        }
        
        public ulong NewThreadUid()
        {
            return Interlocked.Increment(ref _threadUid) - 1;
        }
        
        [DllImport("kernel32.dll")]
        private static extern void ExitThread(uint dwExitCode);
        [DllImport("libc")]
        static extern uint pthread_exit(nint retval);

        public bool TryCrashEmulation(LogClass logClass = LogClass.Application, string error = null)
        {
            if (!string.IsNullOrEmpty(error))
            {
                Logger.Error?.Print(logClass, error);
                Logger.Flush();
            }
            
            if (CrashEmulation != null)
            {
                CrashEmulation(error ?? "");

                GetCurrentProcess().TerminateCurrentProcess();
                
                Translator.TryForceFinishExecution();
                Cpu.LightningJit.Translator.TryForceFinishExecution();

                CurrentThread.ForceThreadStop();

                if (OperatingSystem.IsWindows())
                {
                    ExitThread(0);
                }
                else
                {
                    pthread_exit(nint.Zero);
                }
                
                return true;
            }
            
            return false;
        }
        
        private Result StartInitialProcess(
            ProcessCreationInfo creationInfo,
            ReadOnlySpan<uint> capabilities,
            int mainThreadPriority,
            ThreadStart customThreadStart,
            bool isKip)
        {
            KProcess process = new();

            if (isKip)
            {
                KMemoryRegionManager region = MemoryManager.MemoryRegions[(int)MemoryRegion.Service];
                
                region.AllocatePages(out KPageList pageList, (ulong)creationInfo.CodePagesCount).AbortOnFailure();
                
                process.InitializeKip(
                    creationInfo,
                    capabilities,
                    pageList,
                    ResourceLimit,
                    MemoryRegion.Service,
                    null,
                    customThreadStart).AbortOnFailure();
            }
            else
            {
                process.Initialize(
                    creationInfo,
                    capabilities,
                    ResourceLimit,
                    MemoryRegion.Service,
                    null,
                    customThreadStart).AbortOnFailure();
            }

            process.DefaultCpuCore = KScheduler.CpuCoresCount - 1;

            Processes.TryAdd(process.Pid, process);

            return process.Start(mainThreadPriority, 0x1000UL);
        }

        public void InitializeServices()
        {
            ServiceTable.ServiceShutdownEvent.Reset();
            (ServiceEntry sm, IEnumerable<ServiceEntry> kernel, IEnumerable<ServiceEntry> boot, IEnumerable<ServiceEntry> common) = ServiceTable.GetServices();
            
            StartServices([sm], isKip: true);
            // Wait until Sm is ready before creating the other services
            ServiceTable.WaitSmReady();
            StartServices(kernel, isKip: true);
            ServiceTable.WaitKernelServicesReady();
            StartServices(boot);
            ServiceTable.WaitBootServicesReady();
            StartServices(common);
        }

        private void StartServices(IEnumerable<ServiceEntry> services, bool isKip = false)
        {
            foreach (ServiceEntry service in services)
            {
                const ProcessCreationFlags Flags =
                    ProcessCreationFlags.EnableAslr |
                    ProcessCreationFlags.AddressSpace64Bit |
                    ProcessCreationFlags.Is64Bit |
                    ProcessCreationFlags.PoolPartitionSystem;

                ProcessCreationInfo creationInfo = new(service.Name, 1, 0, 0x8000000, 1, Flags, 0, 0);

                uint[] defaultCapabilities =
                [
                    (((uint)KScheduler.CpuCoresCount - 1) << 24) + (((uint)KScheduler.CpuCoresCount - 1) << 16) + 0x63F7u, // ThreadInfo
                    0x1FFFFFCF, // EnableSystemCalls
                    0x207FFFEF, // EnableSystemCalls?
                    0x47E0060F, // EnableSystemCalls?
                    0x0048BFFF, // KernelVersion
                    0x01007FFF  // HandleTableSize
                ];
                
                uint[] defaultKernelCapabilities =
                [
                    0x1FFFFFCF, // EnableSystemCalls
                    0x207FFFEF, // EnableSystemCalls?
                    0x47E0060F, // EnableSystemCalls?
                    0x01007FFF  // HandleTableSize
                ];

                // TODO:
                // - Pass enough information (capabilities, process creation info, etc) on ServiceEntry for proper initialization.
                StartInitialProcess(creationInfo, isKip ? defaultKernelCapabilities : defaultCapabilities, 44, service.Start, isKip);
            }
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            Dispose(true);
        }
        
        public void Dispose(bool disposing)
        {
            if (Running)
            {
                // "Soft" stops AudioRenderer and AudioManager to avoid some sound between resume and stop.
                if (Device.Current.IsPaused)
                {
                    Device.Current.TogglePauseEmulation(false);
                }

                KProcess terminationProcess = new();
                KThread terminationThread = new();

                terminationThread.Initialize(0, 0, 0, 3, 0, terminationProcess, ThreadType.Kernel, () =>
                {
                    // Force all threads to exit.
                    lock (Processes)
                    {
                        // Terminate application.
                        foreach (KProcess process in Processes.Values.Where(x => x.IsApplication))
                        {
                            process.Terminate();
                            process.Close();
                        }

                        // Terminate services
                        ServiceTable.ServiceShutdownEvent.Set();
                
                        ServiceTable.WaitServicesClosed();

                        Processes.Clear();
                    }

                    // Exit ourself now!
                    CurrentThread.Exit();
                });

                terminationThread.Run();

                // Wait until the thread is actually started.
                while (terminationThread.HostThread.ThreadState == ThreadState.Unstarted)
                {
                    Thread.Sleep(10);
                }

                // Wait until the termination thread is done terminating all the other threads.
                terminationThread.HostThread.Join();
            }
            
            Running = false;

            for (int i = 0; i < KScheduler.CpuCoresCount; i++)
            {
                Schedulers[i].Dispose();
            }

            KTimeManager.Clear();
            // KTimeManager.Dispose();
            KAutoObject.Dispose();
        }
    }
}
