using Ryujinx.Common.Logging;
using Ryujinx.Cpu;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Memory;
using System;
using System.Linq;
using System.Threading;

namespace Ryujinx.HLE.Debugger
{
    public class DebuggerInterface : IDebuggableProcess
    {
        private readonly Barrier _stepBarrier = new(2);
        private KProcess _parent;
        private KThread _steppingThread;

        public IVirtualMemoryManager CpuMemory => _parent.CpuMemory;

        public void Init(KProcess p)
        {
            _parent = p;
        }

        public void DebugStop()
        {
            if (Interlocked.CompareExchange(ref _parent.DebugState, (int)DebugState.Stopping,
                    (int)DebugState.Running) != (int)DebugState.Running)
            {
                return;
            }

            KCriticalSection.Enter();
            lock (_parent._threadingLock)
            {
                foreach (KThread thread in _parent._threads)
                {
                    thread.Suspend(ThreadSchedState.ThreadPaused);
                    thread.Context.RequestInterrupt();
                    if (!thread.DebugHalt.Wait(TimeSpan.FromMilliseconds(50)))
                    {
                        Logger.Warning?.Print(LogClass.Kernel, $"Failed to suspend thread {thread.ThreadUid} in time.");
                    }
                }
            }

            _parent.DebugState = (int)DebugState.Stopped;
            KCriticalSection.Leave();
        }

        public void DebugContinue()
        {
            if (Interlocked.CompareExchange(ref _parent.DebugState, (int)DebugState.Running,
                    (int)DebugState.Stopped) != (int)DebugState.Stopped)
            {
                return;
            }

            KCriticalSection.Enter();
            lock (_parent._threadingLock)
            {
                foreach (KThread thread in _parent._threads)
                {
                    thread.Resume(ThreadSchedState.ThreadPaused);
                }
            }

            KCriticalSection.Leave();
        }

        public void DebugContinue(KThread target)
        {
            Interlocked.Exchange(ref _parent.DebugState, (int)DebugState.Running);

            KCriticalSection.Enter();
            lock (_parent._threadingLock)
            {
                target.Resume(ThreadSchedState.ThreadPaused);
            }

            KCriticalSection.Leave();
        }

        public bool DebugStep(KThread target)
        {
            if (!IsThreadPaused(target))
            {
                return false;
            }

            KCriticalSection.Enter();
            _steppingThread = target;
            bool waiting = target.MutexOwner != null || target.WaitingSync || target.WaitingInArbitration;
            target.Context.RequestDebugStep();
            if (waiting)
            {
                lock (_parent._threadingLock)
                {
                    foreach (KThread thread in _parent._threads)
                    {
                        thread.Resume(ThreadSchedState.ThreadPaused);
                    }
                }
            }
            else
            {
                target.Resume(ThreadSchedState.ThreadPaused);
            }

            KCriticalSection.Leave();

            bool stepTimedOut = false;
            if (!_stepBarrier.SignalAndWait(TimeSpan.FromMilliseconds(2000)))
            {
                Logger.Warning?.Print(LogClass.Kernel, $"Failed to step thread {target.ThreadUid} in time.");
                stepTimedOut = true;
            }

            KCriticalSection.Enter();
            _steppingThread = null;
            if (waiting)
            {
                lock (_parent._threadingLock)
                {
                    foreach (KThread thread in _parent._threads)
                    {
                        thread.Suspend(ThreadSchedState.ThreadPaused);
                    }
                }
            }
            else
            {
                target.Suspend(ThreadSchedState.ThreadPaused);
            }

            KCriticalSection.Leave();

            if (stepTimedOut)
            {
                return false;
            }

            _stepBarrier.SignalAndWait();
            return true;
        }

        public DebugState DebugState => (DebugState)_parent.DebugState;

        public bool IsThreadPaused(KThread target)
        {
            return (target.SchedFlags & ThreadSchedState.ThreadPaused) != 0;
        }

        public ulong[] ThreadUids
        {
            get
            {
                lock (_parent._threadingLock)
                {
                    return _parent._threads
                        .Where(x => !x.TerminationRequested)
                        .Select(x => x.ThreadUid)
                        .ToArray();
                }
            }
        }

        public KThread GetThread(ulong threadUid)
        {
            lock (_parent._threadingLock)
            {
                return _parent._threads.Where(x => !x.TerminationRequested)
                    .FirstOrDefault(x => x.ThreadUid == threadUid);
            }
        }

        public void DebugInterruptHandler(IExecutionContext ctx)
        {
            KCriticalSection.Enter();
            bool stepping = _steppingThread != null;
            KCriticalSection.Leave();
            if (stepping)
            {
                _stepBarrier.SignalAndWait();
                _stepBarrier.SignalAndWait();
            }

            _parent.InterruptHandler(ctx);
        }

        public void InvalidateCacheRegion(ulong address, ulong size)
        {
            _parent.Context.InvalidateCacheRegion(address, size);
        }
    }
}
