using ARMeilleure.State;
using Ryujinx.Common.Logging;
using Ryujinx.Cpu;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Memory;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Threading;

namespace Ryujinx.Horizon.Kernel.Threading
{
    public sealed class KThread : KSynchronizationObject
    {
        private const int TlsUserDisableCountOffset = 0x100;
        private const int TlsUserInterruptFlagOffset = 0x102;

        // Tls -> ThreadType
        private const int TlsThreadTypeOffsetAArch64 = 0x1F8;
        private const int TlsThreadTypeOffsetAArch32 = 0x1FC;

        // Tls -> ThreadType -> Version
        private const int TlsThreadTypeVersionOffsetAArch64 = 0x46;
        private const int TlsThreadTypeVersionOffsetAArch32 = 0x26;

        // Tls -> ThreadType (Version 0) -> ThreadNamePointer
        private const int TlsThreadTypeVersion0ThreadNamePointerOffsetAArch64 = 0x1A8;
        private const int TlsThreadTypeVersion0ThreadNamePointerOffsetAArch32 = 0xE8;

        // Tls -> ThreadType (Version 1) -> ThreadNamePointer
        private const int TlsThreadTypeThreadNamePointerOffsetAArch64 = 0x1A0;
        private const int TlsThreadTypeThreadNamePointerOffsetAArch32 = 0xE4;
        
        public const int MaxWaitSyncObjects = 64;
        
        public Thread HostThread { get; private set; }
        private bool IsThreadNamed { get; set; }
        
        private ManualResetEventSlim _protectedSchedulerWaitEvent;
        public ManualResetEventSlim SchedulerWaitEvent => _protectedSchedulerWaitEvent;
        public IExecutionContext Context { get; private set; }
        public KThreadContext ThreadContext { get; private set; }
        public int DynamicPriority { get; private set; }
        public ulong AffinityMask { get; private set; }
        public ulong ThreadUid { get; private set; }
        private long _totalTimeRunning;
        public long TotalTimeRunning => _totalTimeRunning;
        public KSynchronizationObject SignaledObj { get; set; }
        private ulong _entrypoint;
        private ThreadStart _customThreadStart;
        private bool _forcedUnschedulable;

        public bool IsSchedulable => _customThreadStart == null && !_forcedUnschedulable;
        public ulong MutexAddress { get; set; }
        public int KernelWaitersCount { get; private set; }
        public KProcess Owner { get; private set; }
        public ulong TlsAddress;
        public KSynchronizationObject[] WaitSyncObjects { get; }
        public int[] WaitSyncHandles { get; }
        public long LastScheduledTime { get; set; }
        public readonly LinkedListNode<KThread>[] SiblingsPerCore;
        public LinkedList<KThread> Withholder { get; set; }
        public readonly LinkedListNode<KThread> WithholderNode;
        public readonly LinkedListNode<KThread> ProcessListNode;
        private readonly LinkedList<KThread> _mutexWaiters;
        private readonly LinkedListNode<KThread> _mutexWaiterNode;
        private readonly LinkedList<KThread> _pinnedWaiters;
        private readonly LinkedListNode<KThread> _pinnedWaiterNode;
        public KThread MutexOwner { get; private set; }
        public int ThreadHandleForUserMutex { get; set; }
        private ThreadSchedState _forcePauseFlags;
        private ThreadSchedState _forcePausePermissionFlags;
        public Result ObjSyncResult { get; set; }
        private int BasePriority { get; set; }
        public int PreferredCore { get; set; }
        public int CurrentCore { get; set; }
        public int ActiveCore { get; set; }
        private bool IsPinned { get; set; }
        private ulong _originalAffinityMask;
        private int _originalPreferredCore;
        private int _originalBasePriority;
        private int _coreMigrationDisableCount;
        public ThreadSchedState SchedFlags { get; private set; }
        private int _shallBeTerminated;

        public bool ShallBeTerminated => _shallBeTerminated != 0;

        public bool TerminationRequested => ShallBeTerminated || SchedFlags == ThreadSchedState.Terminated;
        public bool SyncCancelled { get; set; }
        public bool WaitingSync { get; set; }
        private int _hasExited;
        private bool _hasBeenInitialized;
        private bool _hasBeenReleased;
        
        public bool WaitingInArbitration { get; set; }
        
        private readonly Lock _activityOperationLock = new();

        public readonly ManualResetEventSlim DebugHalt = new(false);

        public KThread()
        {
            WaitSyncObjects = new KSynchronizationObject[MaxWaitSyncObjects];
            WaitSyncHandles = new int[MaxWaitSyncObjects];

            SiblingsPerCore = new LinkedListNode<KThread>[KScheduler.CpuCoresCount];

            for (int i = 0; i < SiblingsPerCore.Length; i++)
            {
                SiblingsPerCore[i] = new LinkedListNode<KThread>(this);
            }
            
            _mutexWaiters = [];
            _pinnedWaiters = [];

            WithholderNode = new LinkedListNode<KThread>(this);
            ProcessListNode = new LinkedListNode<KThread>(this);
            _mutexWaiterNode = new LinkedListNode<KThread>(this);
            _pinnedWaiterNode = new LinkedListNode<KThread>(this);
        }
        
        public Result Initialize(
            ulong entrypoint,
            ulong argsPtr,
            ulong stackTop,
            int priority,
            int cpuCore,
            KProcess owner,
            ThreadType type,
            ThreadStart customThreadStart = null)
        {
            if ((uint)type > 3)
            {
                throw new ArgumentException($"Invalid thread type \"{type}\".");
            }

            PreferredCore = cpuCore;
            AffinityMask |= 1UL << cpuCore;

            SchedFlags = ThreadSchedState.Initialized;

            ActiveCore = cpuCore;
            ObjSyncResult = KernelResult.ThreadNotStarted;
            DynamicPriority = priority;
            BasePriority = priority;
            CurrentCore = cpuCore;
            IsPinned = false;

            _entrypoint = entrypoint;
            _customThreadStart = customThreadStart;

            if (type == ThreadType.User)
            {
                if (owner.AllocateThreadLocalStorage(out TlsAddress) != Result.Success)
                {
                    return KernelResult.OutOfMemory;
                }

                MemoryHelper.FillWithZeros(owner.CpuMemory, TlsAddress, KTlsPageInfo.TlsEntrySize);
            }

            bool is64Bits;

            if (owner != null)
            {
                Owner = owner;

                owner.Open();
                owner.IncrementThreadCount();

                is64Bits = owner.Flags.HasFlag(ProcessCreationFlags.Is64Bit);
            }
            else
            {
                is64Bits = true;
            }

            Context = owner?.CreateExecutionContext() ?? new ProcessExecutionContext();

            ThreadContext = new KThreadContext(Context);

            Context.IsAarch32 = !is64Bits;

            Context.SetX(0, argsPtr);

            if (is64Bits)
            {
                Context.SetX(18, KSystemControl.GenerateRandom() | 1);
                Context.SetX(31, stackTop);
            }
            else
            {
                Context.SetX(13, (uint)stackTop);
            }

            Context.TpidrroEl0 = (long)TlsAddress;
            Context.DebugPc = _entrypoint;

            ThreadUid =  Device.Current.System.NewThreadUid();
            Context.ThreadUid = ThreadUid;

            _hasBeenInitialized = true;

            _forcePausePermissionFlags = ThreadSchedState.ForcePauseMask;

            if (owner != null)
            {
                owner.AddThread(this);

                if (owner.IsPaused)
                {
                    KCriticalSection.Enter();

                    if (TerminationRequested)
                    {
                        KCriticalSection.Leave();

                        return Result.Success;
                    }

                    _forcePauseFlags |= ThreadSchedState.ProcessPaused;

                    CombineForcePauseFlags();

                    KCriticalSection.Leave();
                }
            }
            
            HostThread = new Thread(ThreadStart) { Name = "HLE.KThread" };
            
            HostThread.Name = customThreadStart != null ? $"HLE.OsThread.{ThreadUid}" : $"HLE.GuestThread.{ThreadUid}";

            return Result.Success;
        }
        
        public Result Run()
        {
            if (!Device.Current.System.KernelInitialized)
            {
                KCriticalSection.Enter();

                if (!TerminationRequested)
                {
                    _forcePauseFlags |= ThreadSchedState.InitPaused;

                    CombineForcePauseFlags();
                }

                KCriticalSection.Leave();
            }

            Result result = KernelResult.ThreadTerminating;

            KCriticalSection.Enter();

            if (!ShallBeTerminated)
            {
                KThread currentThread = Horizon.CurrentThread;

                while (SchedFlags != ThreadSchedState.Terminated && (currentThread == null || !currentThread.TerminationRequested))
                {
                    if ((SchedFlags & ThreadSchedState.LowMask) != ThreadSchedState.Initialized)
                    {
                        result = KernelResult.InvalidState;
                        break;
                    }

                    if (currentThread == null || currentThread._forcePauseFlags == ThreadSchedState.Initialized)
                    {
                        if (Owner != null && _forcePauseFlags != ThreadSchedState.Initialized)
                        {
                            CombineForcePauseFlags();
                        }

                        SetNewSchedFlags(ThreadSchedState.Runnable);

                        if (_protectedSchedulerWaitEvent == null)
                        {
                            ManualResetEventSlim schedulerWaitEvent = new(false);

                            if (Interlocked.Exchange(ref _protectedSchedulerWaitEvent, schedulerWaitEvent) == null)
                            {
                                HostThread.Start();
                            }
                            else
                            {
                                schedulerWaitEvent.Dispose();
                            }
                        }

                        result = Result.Success;
                        break;
                    }
                    else
                    {
                        currentThread.CombineForcePauseFlags();

                        KCriticalSection.Leave();
                        KCriticalSection.Enter();

                        if (currentThread.ShallBeTerminated)
                        {
                            break;
                        }
                    }
                }
            }

            KCriticalSection.Leave();

            return result;
        }
        
        public ThreadSchedState PrepareForTermination()
        {
            KCriticalSection.Enter();

            KThread currentThread = Horizon.CurrentThread;

            if (Owner != null && currentThread != null && Owner.PinnedThreads[currentThread.CurrentCore] == this)
            {
                Owner.UnpinThread(this);
            }

            ThreadSchedState result;

            if (Interlocked.Exchange(ref _shallBeTerminated, 1) == 0)
            {
                if ((SchedFlags & ThreadSchedState.LowMask) == ThreadSchedState.Initialized)
                {
                    SchedFlags = ThreadSchedState.Terminated;
                    return ThreadSchedState.Terminated;
                }
                
                if (_forcePauseFlags != ThreadSchedState.Initialized)
                {
                    _forcePauseFlags &= ~ThreadSchedState.ThreadPaused;

                    ThreadSchedState oldSchedFlags = SchedFlags;

                    SchedFlags &= ThreadSchedState.LowMask;

                    AdjustScheduling(oldSchedFlags);
                }

                if (BasePriority >= 0x10)
                {
                    SetPriority(0xF);
                }

                if ((SchedFlags & ThreadSchedState.LowMask) == ThreadSchedState.Runnable)
                {
                    // TODO: GIC distributor stuffs (sgir changes ect)
                    Context.RequestInterrupt();
                }

                SignaledObj = null;
                ObjSyncResult = KernelResult.ThreadTerminating;

                ReleaseAndResume();
            }

            result = SchedFlags;

            KCriticalSection.Leave();

            return result & ThreadSchedState.LowMask;
        }
        
        public void Terminate()
        {
            ThreadSchedState state = PrepareForTermination();

            if (Horizon.CurrentThread == this && state != ThreadSchedState.Terminated)
            {
                Wait(new KSynchronizationObject[] { this }, -1, out _);
            }
        }
        
        public void HandlePostSyscall()
        {
            ThreadSchedState state;

            do
            {
                if (TerminationRequested)
                {
                    Exit();

                    // As the death of the thread is handled by the CPU emulator, we differ from the official kernel and return here.
                    break;
                }

                KCriticalSection.Enter();

                if (TerminationRequested)
                {
                    state = ThreadSchedState.Terminated;
                }
                else
                {
                    if (_forcePauseFlags != ThreadSchedState.Initialized)
                    {
                        CombineForcePauseFlags();
                    }

                    state = ThreadSchedState.Runnable;
                }

                KCriticalSection.Leave();
            } while (state == ThreadSchedState.Terminated);
        }
        
        public void Exit()
        {
            // TODO: Debug event.

            if (Owner != null)
            {
                Owner.ResourceLimit?.Release(LimitableResource.Thread, 0, 1);

                _hasBeenReleased = true;
            }

            KCriticalSection.Enter();

            _forcePauseFlags &= ~ThreadSchedState.ForcePauseMask;
            _forcePausePermissionFlags = 0;

            bool decRef = ExitImpl();

            Context.StopRunning();

            KCriticalSection.Leave();

            if (decRef)
            {
                Close();
            }
        }
        
        private bool ExitImpl()
        {
            KCriticalSection.Enter();

            SetNewSchedFlags(ThreadSchedState.Terminated);

            bool decRef = Interlocked.Exchange(ref _hasExited, 1) == 0;

            NotifyAvailable(); 

            KCriticalSection.Leave();

            return decRef;
        }
        
        private int GetEffectiveRunningCore()
        {
            for (int coreNumber = 0; coreNumber < KScheduler.CpuCoresCount; coreNumber++)
            {
                if ( Device.Current.System.Schedulers[coreNumber].CurrentThread == this)
                {
                    return coreNumber;
                }
            }

            return -1;
        }
        
        public Result Sleep(long timeout)
        {
            KCriticalSection.Enter();

            if (TerminationRequested)
            {
                KCriticalSection.Leave();

                return KernelResult.ThreadTerminating;
            }

            SetNewSchedFlags(ThreadSchedState.Waiting);

            if (timeout > 0)
            {
                KTimeManager.ScheduleFutureInvocation(this, timeout);
            }

            KCriticalSection.Leave();

            if (timeout > 0)
            { 
                KTimeManager.UnscheduleFutureInvocation(this);
            }

            return Result.Success;
        }
        
        public void SetPriority(int priority)
        {
            KCriticalSection.Enter();

            if (IsPinned)
            {
                _originalBasePriority = priority;
            }
            else
            {
                BasePriority = priority;
            }

            UpdatePriorityInheritance();

            KCriticalSection.Leave();
        }
        
        public void Suspend(ThreadSchedState type)
        {
            _forcePauseFlags |= type;

            CombineForcePauseFlags();
        }
        
        public void Resume(ThreadSchedState type)
        {
            ThreadSchedState oldForcePauseFlags = _forcePauseFlags;

            _forcePauseFlags &= ~type;

            if ((oldForcePauseFlags & ~type) == ThreadSchedState.Initialized)
            {
                ThreadSchedState oldSchedFlags = SchedFlags;

                SchedFlags &= ThreadSchedState.LowMask;

                AdjustScheduling(oldSchedFlags);
            }
        }
        
        public Result SetActivity(bool pause)
        {
            lock (_activityOperationLock)
            {
                Result result = Result.Success;

                KCriticalSection.Enter();

                ThreadSchedState lowNibble = SchedFlags & ThreadSchedState.LowMask;

                if (lowNibble is not ThreadSchedState.Waiting and not ThreadSchedState.Runnable)
                {
                    KCriticalSection.Leave();

                    return KernelResult.InvalidState;
                }

                if (!TerminationRequested)
                {
                    if (pause)
                    {
                        // Pause, the force pause flag should be clear (thread is NOT paused).
                        if ((_forcePauseFlags & ThreadSchedState.ThreadPaused) == 0)
                        {
                            Suspend(ThreadSchedState.ThreadPaused);
                        }
                        else
                        {
                            result = KernelResult.InvalidState;
                        }
                    }
                    else
                    {
                        // Unpause, the force pause flag should be set (thread is paused).
                        if ((_forcePauseFlags & ThreadSchedState.ThreadPaused) != 0)
                        {
                            Resume(ThreadSchedState.ThreadPaused);
                        }
                        else
                        {
                            result = KernelResult.InvalidState;
                        }
                    }
                }

                KCriticalSection.Leave();

                if (result == Result.Success && pause)
                {
                    bool isThreadRunning = true;

                    while (isThreadRunning)
                    {
                        KCriticalSection.Enter();

                        if (TerminationRequested)
                        {
                            KCriticalSection.Leave();

                            break;
                        }

                        isThreadRunning = false;

                        if (IsPinned)
                        {
                            KThread currentThread = Horizon.CurrentThread;

                            if (currentThread.TerminationRequested)
                            {
                                KCriticalSection.Leave();

                                result = KernelResult.ThreadTerminating;

                                break;
                            }

                            _pinnedWaiters.AddLast(_pinnedWaiterNode);

                            currentThread.Reschedule(ThreadSchedState.Waiting);
                        }
                        else
                        {
                            isThreadRunning = GetEffectiveRunningCore() >= 0;
                        }

                        KCriticalSection.Leave();
                    }
                }

                return result;
            }
        }
        
        public Result GetThreadContext3(out ThreadContext context)
        {
            context = default;

            lock (_activityOperationLock)
            {
                KCriticalSection.Enter();

                if ((_forcePauseFlags & ThreadSchedState.ThreadPaused) == 0)
                {
                    KCriticalSection.Leave();

                    return KernelResult.InvalidState;
                }

                if (!TerminationRequested)
                {
                    context = GetCurrentContext();
                }

                KCriticalSection.Leave();
            }

            return Result.Success;
        }
        
        private static uint GetPsr(IExecutionContext context)
        {
            return context.Pstate & 0xFF0FFE20;
        }
        
        private const long ContextCacheDurationTicks = 800_000; // ~0.8ms cache lifetime

        private ThreadContext _cachedContext;
        private long _contextCacheTimestamp;
        private bool _hasValidContextCache;
        
        private ThreadContext GetCurrentContext()
        {
            var now = DateTime.UtcNow.Ticks;

            // Cache hit
            if (_hasValidContextCache && (now - _contextCacheTimestamp) < ContextCacheDurationTicks)
            {
                return _cachedContext;
            }

            const int MaxRegistersAArch32 = 15;
            const int MaxFpuRegistersAArch32 = 16;

            ThreadContext context = new();
            Span<ulong> registersSpan = context.Registers.AsSpan();
            Span<V128> fpuRegistersSpan = context.FpuRegisters.AsSpan();

            if (Owner.Flags.HasFlag(ProcessCreationFlags.Is64Bit))
            {
                for (int i = 0; i < registersSpan.Length; i++)
                {
                    registersSpan[i] = Context.GetX(i);
                }
                for (int i = 0; i < fpuRegistersSpan.Length; i++)
                {
                    fpuRegistersSpan[i] = Context.GetV(i);
                }
                context.Fp = Context.GetX(29);
                context.Lr = Context.GetX(30);
                context.Sp = Context.GetX(31);
                context.Pc = Context.Pc;
                context.Pstate = GetPsr(Context);
                context.Tpidr = (ulong)Context.TpidrroEl0;
            }
            else
            {
                for (int i = 0; i < MaxRegistersAArch32; i++)
                {
                    registersSpan[i] = (uint)Context.GetX(i);
                }
                for (int i = 0; i < MaxFpuRegistersAArch32; i++)
                {
                    fpuRegistersSpan[i] = Context.GetV(i);
                }
                context.Pc = (uint)Context.Pc;
                context.Pstate = GetPsr(Context);
                context.Tpidr = (uint)Context.TpidrroEl0;
            }

            context.Fpcr = Context.Fpcr;
            context.Fpsr = Context.Fpsr;

            // Update cache
            _cachedContext = context;
            _contextCacheTimestamp = now;
            _hasValidContextCache = true;

            return context;
        }
        
        public void CancelSynchronization()
        {
            KCriticalSection.Enter();

            if ((SchedFlags & ThreadSchedState.LowMask) != ThreadSchedState.Waiting || !WaitingSync)
            {
                SyncCancelled = true;
            }
            else if (Withholder != null)
            {
                Withholder.Remove(WithholderNode);

                SetNewSchedFlags(ThreadSchedState.Runnable);

                Withholder = null;

                SyncCancelled = true;
            }
            else
            {
                SignaledObj = null;
                ObjSyncResult = KernelResult.Cancelled;

                SetNewSchedFlags(ThreadSchedState.Runnable);

                SyncCancelled = false;
            }

            KCriticalSection.Leave();
        }
        
        public Result SetCoreAndAffinityMask(int newCore, ulong newAffinityMask)
        {
            lock (_activityOperationLock)
            {
                KCriticalSection.Enter();

                bool isCoreMigrationDisabled = _coreMigrationDisableCount != 0;

                // The value -3 is "do not change the preferred core".
                if (newCore == -3)
                {
                    newCore = isCoreMigrationDisabled ? _originalPreferredCore : PreferredCore;

                    if ((newAffinityMask & (1UL << newCore)) == 0)
                    {
                        KCriticalSection.Leave();

                        return KernelResult.InvalidCombination;
                    }
                }

                if (isCoreMigrationDisabled)
                {
                    _originalPreferredCore = newCore;
                    _originalAffinityMask = newAffinityMask;
                }
                else
                {
                    ulong oldAffinityMask = AffinityMask;

                    PreferredCore = newCore;
                    AffinityMask = newAffinityMask;

                    if (oldAffinityMask != newAffinityMask)
                    {
                        int oldCore = ActiveCore;

                        if (oldCore >= 0 && ((AffinityMask >> oldCore) & 1) == 0)
                        {
                            if (PreferredCore < 0)
                            {
                                ActiveCore = sizeof(ulong) * 8 - 1 - BitOperations.LeadingZeroCount(AffinityMask);
                            }
                            else
                            {
                                ActiveCore = PreferredCore;
                            }
                        }

                        AdjustSchedulingForNewAffinity(oldAffinityMask, oldCore);
                    }
                }

                KCriticalSection.Leave();

                bool targetThreadPinned = true;

                while (targetThreadPinned)
                {
                    KCriticalSection.Enter();

                    if (TerminationRequested)
                    {
                        KCriticalSection.Leave();

                        break;
                    }

                    targetThreadPinned = false;

                    int coreNumber = GetEffectiveRunningCore();
                    bool isPinnedThreadCurrentlyRunning = coreNumber >= 0;

                    if (isPinnedThreadCurrentlyRunning && ((1UL << coreNumber) & AffinityMask) == 0)
                    {
                        if (IsPinned)
                        {
                            KThread currentThread = Horizon.CurrentThread;

                            if (currentThread.TerminationRequested)
                            {
                                KCriticalSection.Leave();

                                return KernelResult.ThreadTerminating;
                            }

                            _pinnedWaiters.AddLast(_pinnedWaiterNode);

                            currentThread.Reschedule(ThreadSchedState.Waiting);
                        }
                        else
                        {
                            targetThreadPinned = true;
                        }
                    }

                    KCriticalSection.Leave();
                }

                return Result.Success;
            }
        }
        
        private void CombineForcePauseFlags()
        {
            ThreadSchedState oldFlags = SchedFlags;
            ThreadSchedState lowNibble = SchedFlags & ThreadSchedState.LowMask;

            SchedFlags = lowNibble | (_forcePauseFlags & _forcePausePermissionFlags);

            AdjustScheduling(oldFlags);
        }
        
        private void SetNewSchedFlags(ThreadSchedState newFlags)
        {
            KCriticalSection.Enter();

            ThreadSchedState oldFlags = SchedFlags;

            SchedFlags = (oldFlags & ThreadSchedState.HighMask) | newFlags;

            if ((oldFlags & ThreadSchedState.LowMask) != newFlags)
            {
                AdjustScheduling(oldFlags);
            }

            KCriticalSection.Leave();
        }
        
        public void ReleaseAndResume()
        {
            KCriticalSection.Enter();

            if ((SchedFlags & ThreadSchedState.LowMask) == ThreadSchedState.Waiting)
            {
                if (Withholder != null)
                {
                    Withholder.Remove(WithholderNode);

                    SetNewSchedFlags(ThreadSchedState.Runnable);

                    Withholder = null;
                }
                else
                {
                    SetNewSchedFlags(ThreadSchedState.Runnable);
                }
            }

            KCriticalSection.Leave();
        }
        
        public void Reschedule(ThreadSchedState newFlags)
        {
            KCriticalSection.Enter();

            ThreadSchedState oldFlags = SchedFlags;

            SchedFlags = (oldFlags & ThreadSchedState.HighMask) |
                         (newFlags & ThreadSchedState.LowMask);

            AdjustScheduling(oldFlags);

            KCriticalSection.Leave();
        }
        
        public void AddMutexWaiter(KThread requester)
        {
            AddToMutexWaitersList(requester);

            requester.MutexOwner = this;

            UpdatePriorityInheritance();
        }
        
        public void RemoveMutexWaiter(KThread thread)
        {
            if (thread._mutexWaiterNode?.List != null)
            {
                _mutexWaiters.Remove(thread._mutexWaiterNode);
            }

            thread.MutexOwner = null;

            UpdatePriorityInheritance();
        }
        
        public KThread RelinquishMutex(ulong mutexAddress, out int count)
        {
            count = 0;

            if (_mutexWaiters.First == null)
            {
                return null;
            }

            KThread newMutexOwner = null;

            LinkedListNode<KThread> currentNode = _mutexWaiters.First;

            do
            {
                // Skip all threads that are not waiting for this mutex.
                while (currentNode != null && currentNode.Value.MutexAddress != mutexAddress)
                {
                    currentNode = currentNode.Next;
                }

                if (currentNode == null)
                {
                    break;
                }

                LinkedListNode<KThread> nextNode = currentNode.Next;

                _mutexWaiters.Remove(currentNode);

                currentNode.Value.MutexOwner = newMutexOwner;

                if (newMutexOwner != null)
                {
                    // New owner was already selected, re-insert on new owner list.
                    newMutexOwner.AddToMutexWaitersList(currentNode.Value);
                }
                else
                {
                    // New owner not selected yet, use current thread.
                    newMutexOwner = currentNode.Value;
                }

                count++;

                currentNode = nextNode;
            }
            while (currentNode != null);

            if (newMutexOwner != null)
            {
                UpdatePriorityInheritance();

                newMutexOwner.UpdatePriorityInheritance();
            }

            return newMutexOwner;
        }
        
        private void UpdatePriorityInheritance()
        {
            // If any of the threads waiting for the mutex has
            // higher priority than the current thread, then
            // the current thread inherits that priority.
            int highestPriority = BasePriority;

            if (_mutexWaiters.First != null)
            {
                int waitingDynamicPriority = _mutexWaiters.First.Value.DynamicPriority;

                if (waitingDynamicPriority < highestPriority)
                {
                    highestPriority = waitingDynamicPriority;
                }
            }

            if (highestPriority != DynamicPriority)
            {
                int oldPriority = DynamicPriority;

                DynamicPriority = highestPriority;

                AdjustSchedulingForNewPriority(oldPriority);

                if (MutexOwner != null)
                {
                    // Remove and re-insert to ensure proper sorting based on new priority.
                    MutexOwner._mutexWaiters.Remove(_mutexWaiterNode);

                    MutexOwner.AddToMutexWaitersList(this);

                    MutexOwner.UpdatePriorityInheritance();
                }
            }
        }
        
        private void AddToMutexWaitersList(KThread thread)
        {
            LinkedListNode<KThread> nextPrio = _mutexWaiters.First;

            int currentPriority = thread.DynamicPriority;

            while (nextPrio != null && nextPrio.Value.DynamicPriority <= currentPriority)
            {
                nextPrio = nextPrio.Next;
            }

            if (nextPrio != null)
            {
                _mutexWaiters.AddBefore(nextPrio, thread._mutexWaiterNode);
            }
            else
            {
                _mutexWaiters.AddLast(thread._mutexWaiterNode);
            }
        }
        
        private void AdjustScheduling(ThreadSchedState oldFlags)
        {
            if (oldFlags == SchedFlags)
            {
                return;
            }

            if (!IsSchedulable)
            {
                if (!_forcedUnschedulable)
                {
                    // Ensure our thread is running and we have an event.
                    if (_protectedSchedulerWaitEvent == null)
                    {
                        ManualResetEventSlim schedulerWaitEvent = new(false);

                        if (Interlocked.Exchange(ref _protectedSchedulerWaitEvent, schedulerWaitEvent) == null)
                        {
                            HostThread.Start();
                        }
                        else
                        {
                            schedulerWaitEvent.Dispose();
                        }
                    }

                    // If the thread is not schedulable, we want to just run or pause
                    // it directly as we don't care about priority or the core it is
                    // running on in this case.

                    if (SchedFlags == ThreadSchedState.Runnable)
                    {
                        _protectedSchedulerWaitEvent.Set();
                    }
                    else
                    {
                        _protectedSchedulerWaitEvent.Reset();
                    }
                }

                return;
            }

            if (oldFlags == ThreadSchedState.Runnable)
            {
                // Was running, now it's stopped.
                if (ActiveCore >= 0)
                {
                    Device.Current.System.PriorityQueue.Unschedule(DynamicPriority, ActiveCore, this);
                }

                for (int core = 0; core < KScheduler.CpuCoresCount; core++)
                {
                    if (core != ActiveCore && ((AffinityMask >> core) & 1) != 0)
                    { 
                        Device.Current.System.PriorityQueue.Unsuggest(DynamicPriority, core, this);
                    }
                }
            }
            else if (SchedFlags == ThreadSchedState.Runnable)
            {
                // Was stopped, now it's running.
                if (ActiveCore >= 0)
                {
                    Device.Current.System.PriorityQueue.Schedule(DynamicPriority, ActiveCore, this);
                }

                for (int core = 0; core < KScheduler.CpuCoresCount; core++)
                {
                    if (core != ActiveCore && ((AffinityMask >> core) & 1) != 0)
                    {
                        Device.Current.System.PriorityQueue.Suggest(DynamicPriority, core, this);
                    }
                }
            }

            KScheduler.ThreadReselectionRequested = true;
        }
        
        private void AdjustSchedulingForNewPriority(int oldPriority)
        {
            if (SchedFlags != ThreadSchedState.Runnable || !IsSchedulable)
            {
                return;
            }

            // Remove thread from the old priority queues.
            if (ActiveCore >= 0)
            {
                Device.Current.System.PriorityQueue.Unschedule(oldPriority, ActiveCore, this);
            }

            for (int core = 0; core < KScheduler.CpuCoresCount; core++)
            {
                if (core != ActiveCore && ((AffinityMask >> core) & 1) != 0)
                {
                    Device.Current.System.PriorityQueue.Unsuggest(oldPriority, core, this);
                }
            }

            // Add thread to the new priority queues.
            KThread currentThread = Horizon.CurrentThread;

            if (ActiveCore >= 0)
            {
                if (currentThread == this)
                {
                    Device.Current.System.PriorityQueue.SchedulePrepend(DynamicPriority, ActiveCore, this);
                }
                else
                {
                    Device.Current.System.PriorityQueue.Schedule(DynamicPriority, ActiveCore, this);
                }
            }

            for (int core = 0; core < KScheduler.CpuCoresCount; core++)
            {
                if (core != ActiveCore && ((AffinityMask >> core) & 1) != 0)
                {
                    Device.Current.System.PriorityQueue.Suggest(DynamicPriority, core, this);
                }
            }

            KScheduler.ThreadReselectionRequested = true;
        }
        
        private void AdjustSchedulingForNewAffinity(ulong oldAffinityMask, int oldCore)
        {
            if (SchedFlags != ThreadSchedState.Runnable || DynamicPriority >= KScheduler.PrioritiesCount || !IsSchedulable)
            {
                return;
            }

            // Remove thread from the old priority queues.
            for (int core = 0; core < KScheduler.CpuCoresCount; core++)
            {
                if (((oldAffinityMask >> core) & 1) != 0)
                {
                    if (core == oldCore)
                    {
                        Device.Current.System.PriorityQueue.Unschedule(DynamicPriority, core, this);
                    }
                    else
                    {
                        Device.Current.System.PriorityQueue.Unsuggest(DynamicPriority, core, this);
                    }
                }
            }

            // Add thread to the new priority queues.
            for (int core = 0; core < KScheduler.CpuCoresCount; core++)
            {
                if (((AffinityMask >> core) & 1) != 0)
                {
                    if (core == ActiveCore)
                    {
                        Device.Current.System.PriorityQueue.Schedule(DynamicPriority, core, this);
                    }
                    else
                    {
                        Device.Current.System.PriorityQueue.Suggest(DynamicPriority, core, this);
                    }
                }
            }

            KScheduler.ThreadReselectionRequested = true;
        }
        
        public void SetEntryArguments(long argsPtr, int threadHandle)
        {
            Context.SetX(0, (ulong)argsPtr);
            Context.SetX(1, (ulong)threadHandle);
        }

        public void TimeUp()
        {
            ReleaseAndResume();
        }

        public string GetGuestStackTrace()
        {
            return Owner.ProcessDebugger.GetGuestStackTrace(this);
        }

        public string GetGuestRegisterPrintout()
        {
            return Owner.ProcessDebugger.GetCpuRegisterPrintout(this);
        }

        public void PrintGuestStackTrace()
        {
            Logger.Info?.Print(LogClass.Cpu, $"Guest stack trace:\n{GetGuestStackTrace()}\n");
        }

        public void PrintGuestRegisterPrintout()
        {
            Logger.Info?.Print(LogClass.Cpu, $"Guest CPU registers:\n{GetGuestRegisterPrintout()}\n");
        }

        public void AddCpuTime(long ticks)
        {
            Interlocked.Add(ref _totalTimeRunning, ticks);
        }

        private void ThreadStart()
        {
            _protectedSchedulerWaitEvent.Wait();
            DebugHalt.Reset();
            
            Horizon.RegisterThread(this);

            if (_customThreadStart != null)
            {
                _customThreadStart();

                // Ensure that anything trying to join the HLE thread is unblocked.
                Exit();
                HandlePostSyscall();
            }
            else
            {
                Owner.Context.Execute(Context, _entrypoint);
            }

            Context.Dispose();
            _protectedSchedulerWaitEvent.Dispose();
        }

        public void ForceThreadStop()
        {
            Context.Dispose();
            _protectedSchedulerWaitEvent.Dispose();
        }
        
        public void MakeUnschedulable()
        {
            _forcedUnschedulable = true;
        }

        public override bool IsSignaled()
        {
            return _hasExited != 0;
        }
        
        protected override void Destroy()
        {
            if (_hasBeenInitialized)
            {
                FreeResources();

                bool released = Owner != null || _hasBeenReleased;

                if (Owner != null)
                {
                    Owner.ResourceLimit?.Release(LimitableResource.Thread, 1, released ? 0 : 1);

                    Owner.Close();
                }
                else
                {
                    Device.Current.System.ResourceLimit.Release(LimitableResource.Thread, 1, released ? 0 : 1);
                }
            }
        }
        
        private void FreeResources()
        {
            Owner?.RemoveThread(this);

            if (TlsAddress != 0 && Owner?.FreeThreadLocalStorage(TlsAddress) != Result.Success)
            {
                throw new InvalidOperationException("Unexpected failure freeing thread local storage.");
            }

            KCriticalSection.Enter();

            // Wake up all threads that may be waiting for a mutex being held by this thread.
            foreach (KThread thread in _mutexWaiters)
            {
                thread.MutexOwner = null;
                thread._originalPreferredCore = 0;
                thread.ObjSyncResult = KernelResult.InvalidState;

                thread.ReleaseAndResume();
            }

            KCriticalSection.Leave();

            Owner?.DecrementThreadCountAndTerminateIfZero();
        }
        
        public void Pin()
        {
            IsPinned = true;
            _coreMigrationDisableCount++;

            int activeCore = ActiveCore;

            _originalPreferredCore = PreferredCore;
            _originalAffinityMask = AffinityMask;

            ActiveCore = CurrentCore;
            PreferredCore = CurrentCore;
            AffinityMask = 1UL << CurrentCore;

            if (activeCore != CurrentCore || _originalAffinityMask != AffinityMask)
            {
                AdjustSchedulingForNewAffinity(_originalAffinityMask, activeCore);
            }

            _originalBasePriority = BasePriority;
            BasePriority = Math.Min(_originalBasePriority, BitOperations.TrailingZeroCount(Owner.Capabilities.AllowedThreadPriosMask) - 1);
            UpdatePriorityInheritance();

            // Disallows thread pausing
            _forcePausePermissionFlags &= ~ThreadSchedState.ThreadPaused;
            CombineForcePauseFlags();

            // TODO: Assign reduced SVC permissions
        }
        
        public void Unpin()
        {
            IsPinned = false;
            _coreMigrationDisableCount--;

            ulong affinityMask = AffinityMask;
            int activeCore = ActiveCore;

            PreferredCore = _originalPreferredCore;
            AffinityMask = _originalAffinityMask;

            if (AffinityMask != affinityMask)
            {
                if ((AffinityMask & 1UL << ActiveCore) != 0)
                {
                    if (PreferredCore >= 0)
                    {
                        ActiveCore = PreferredCore;
                    }
                    else
                    {
                        ActiveCore = sizeof(ulong) * 8 - 1 - BitOperations.LeadingZeroCount(AffinityMask);
                    }

                    AdjustSchedulingForNewAffinity(affinityMask, activeCore);
                }
            }

            BasePriority = _originalBasePriority;
            UpdatePriorityInheritance();

            if (!TerminationRequested)
            {
                // Allows thread pausing
                _forcePausePermissionFlags |= ThreadSchedState.ThreadPaused;
                CombineForcePauseFlags();

                // TODO: Restore SVC permissions
            }

            // Wake up waiters
            foreach (KThread waiter in _pinnedWaiters)
            {
                waiter.ReleaseAndResume();
            }

            _pinnedWaiters.Clear();
        }
        
        public void SynchronizePreemptionState()
        {
            KCriticalSection.Enter();

            if (Owner != null && Owner.PinnedThreads[CurrentCore] == this)
            {
                ClearUserInterruptFlag();

                Owner.UnpinThread(this);
            }

            KCriticalSection.Leave();
        }
        
        public ushort GetUserDisableCount()
        {
            return Owner.CpuMemory.Read<ushort>(TlsAddress + TlsUserDisableCountOffset);
        }

        public void SetUserInterruptFlag()
        {
            Owner.CpuMemory.Write<ushort>(TlsAddress + TlsUserInterruptFlagOffset, 1);
        }

        public void ClearUserInterruptFlag()
        {
            Owner.CpuMemory.Write<ushort>(TlsAddress + TlsUserInterruptFlagOffset, 0);
        }
        
        public void CheckHostThreadName()
        {
            if (!IsThreadNamed && !string.IsNullOrEmpty(GetThreadName()))
            {
                HostThread.Name = $"<{GetThreadName()}>";
                IsThreadNamed = true;
            }
        }
        
        public string GetThreadName()
        {
            try
            {
                ulong threadNamePtr = 0;
                if (Context.IsAarch32)
                {
                    uint threadTypePtr32 = Owner.CpuMemory.Read<uint>(TlsAddress + TlsThreadTypeOffsetAArch32);
                    if (threadTypePtr32 == 0)
                    {
                        return "";
                    }

                    ushort version = Owner.CpuMemory.Read<ushort>(threadTypePtr32 + TlsThreadTypeVersionOffsetAArch32);
                    switch (version)
                    {
                        case 0x0000:
                        case 0xFFFF:
                            threadNamePtr = Owner.CpuMemory.Read<uint>(threadTypePtr32 + TlsThreadTypeVersion0ThreadNamePointerOffsetAArch32);
                            break;
                        case 0x0001:
                            threadNamePtr = Owner.CpuMemory.Read<uint>(threadTypePtr32 + TlsThreadTypeThreadNamePointerOffsetAArch32);
                            break;
                        default:
                            Logger.Warning?.Print(LogClass.Kernel, $"Unknown ThreadType struct version: {version}");
                            break;
                    }
                }
                else
                {
                    ulong threadTypePtr64 = Owner.CpuMemory.Read<ulong>(TlsAddress + TlsThreadTypeOffsetAArch64);
                    if (threadTypePtr64 == 0)
                    {
                        return "";
                    }

                    ushort version = Owner.CpuMemory.Read<ushort>(threadTypePtr64 + TlsThreadTypeVersionOffsetAArch64);
                    switch (version)
                    {
                        case 0x0000:
                        case 0xFFFF:
                            threadNamePtr = Owner.CpuMemory.Read<ulong>(threadTypePtr64 + TlsThreadTypeVersion0ThreadNamePointerOffsetAArch64);
                            break;
                        case 0x0001:
                            threadNamePtr = Owner.CpuMemory.Read<ulong>(threadTypePtr64 + TlsThreadTypeThreadNamePointerOffsetAArch64);
                            break;
                        default:
                            Logger.Warning?.Print(LogClass.Kernel, $"Unknown ThreadType struct version: {version}");
                            break;
                    }
                }

                if (threadNamePtr == 0)
                {
                    return "";
                }

                List<byte> nameBytes = new();
                for (int i = 0; i < 0x20; i++)
                {
                    byte b = Owner.CpuMemory.Read<byte>(threadNamePtr + (ulong)i);
                    if (b == 0)
                    {
                        break;
                    }
                    nameBytes.Add(b);
                }
                return Encoding.UTF8.GetString(nameBytes.ToArray());

            } catch (InvalidMemoryRegionException)
            {
                Logger.Warning?.Print(LogClass.Kernel, "Failed to get thread name.");
                return "";
            } catch (Exception e) {
                Logger.Error?.Print(LogClass.Kernel, $"Error getting thread name: {e.Message}");
                return "";
            }
        }
    }
}
