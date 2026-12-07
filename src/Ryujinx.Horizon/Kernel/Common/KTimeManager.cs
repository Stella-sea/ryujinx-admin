using Ryujinx.Common;
using Ryujinx.Common.PreciseSleep;
using Ryujinx.Horizon.Kernel.Threading;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Ryujinx.Horizon.Kernel.Common
{
    public static class KTimeManager
    {
        public static readonly long DefaultTimeIncrementNanoseconds = ConvertGuestTicksToNanoseconds(2);

        private class WaitingThread
        {
            public KThread Thread { get; }
            public long TimePoint { get; }

            public WaitingThread(KThread schedulerObj, long timePoint)
            {
                Thread = schedulerObj;
                TimePoint = timePoint;
            }
        }
        
        private static readonly List<WaitingThread> _waitingObjects;
        private static IPreciseSleepEvent _waitEvent;
        private static bool _keepRunning;
        private static long _enforceWakeupFromSpinWait;

        private const long NanosecondsPerSecond = 1000000000L;
        private const long NanosecondsPerMillisecond = 1000000L;

        static KTimeManager()
        {
            _waitingObjects = [];
            _keepRunning = true;
            
            Thread work = new(WaitAndCheckScheduledObjects)
            {
                Name = "HLE.TimeManager",
            };

            work.Start();
        }

        public static void ScheduleFutureInvocation(KThread schedulerObj, long timeout)
        {
            long startTime = PerformanceCounter.ElapsedTicks;
            long timePoint = startTime + ConvertNanosecondsToHostTicks(timeout);

            if (timePoint < startTime)
            {
                timePoint = long.MaxValue;
            }

            timePoint = _waitEvent?.AdjustTimePoint(timePoint, timeout) ?? timePoint;

            lock (KCriticalSection.Lock)
            {
                _waitingObjects.Add(new WaitingThread(schedulerObj, timePoint));

                if (timeout < NanosecondsPerMillisecond)
                {
                    Interlocked.Exchange(ref _enforceWakeupFromSpinWait, 1);
                }
            }

            _waitEvent?.Signal();
        }

        public static void UnscheduleFutureInvocation(KThread schedulerObj)
        {
            lock (KCriticalSection.Lock)
            {
                for (int index = _waitingObjects.Count - 1; index >= 0; index--)
                {
                    if (_waitingObjects[index].Thread == schedulerObj)
                    {
                        _waitingObjects.RemoveAt(index);
                    }
                }
            }
        }

        private static void WaitAndCheckScheduledObjects()
        {
            WaitingThread next;

            using (_waitEvent = PreciseSleepHelper.CreateEvent())
            {
                while (_keepRunning)
                {
                    lock (KCriticalSection.Lock)
                    {
                        Interlocked.Exchange(ref _enforceWakeupFromSpinWait, 0);

                        next = GetNextWaitingObject();
                    }

                    if (next != null)
                    {
                        long timePoint = PerformanceCounter.ElapsedTicks;

                        if (next.TimePoint > timePoint)
                        {
                            if (!_waitEvent.SleepUntil(next.TimePoint))
                            {
                                PreciseSleepHelper.SpinWaitUntilTimePoint(next.TimePoint, ref _enforceWakeupFromSpinWait);
                            }
                        }

                        bool timeUp = PerformanceCounter.ElapsedTicks >= next.TimePoint;

                        if (timeUp)
                        {
                            lock (KCriticalSection.Lock)
                            {
                                if (_waitingObjects.Remove(next))
                                {
                                    next.Thread.TimeUp();
                                }
                            }
                        }
                    }
                    else
                    {
                        _waitEvent.Sleep();
                    }
                }
            }

            _waitEvent = null;
        }

        private static WaitingThread GetNextWaitingObject()
        {
            WaitingThread selected = null;

            long lowestTimePoint = long.MaxValue;

            for (int index = _waitingObjects.Count - 1; index >= 0; index--)
            {
                WaitingThread current = _waitingObjects[index];

                if (current.TimePoint <= lowestTimePoint)
                {
                    selected = current;
                    lowestTimePoint = current.TimePoint;
                }
            }

            return selected;
        }

        public static long ConvertNanosecondsToMilliseconds(long time)
        {
            time /= NanosecondsPerMillisecond;

            if ((ulong)time > int.MaxValue)
            {
                return int.MaxValue;
            }

            return time;
        }

        public static long ConvertMillisecondsToNanoseconds(long time)
        {
            return time * NanosecondsPerMillisecond;
        }

        public static long ConvertNanosecondsToHostTicks(long ns)
        {
            long nsDiv = ns / NanosecondsPerSecond;
            long nsMod = ns % NanosecondsPerSecond;
            long tickDiv = PerformanceCounter.TicksPerSecond / NanosecondsPerSecond;
            long tickMod = PerformanceCounter.TicksPerSecond % NanosecondsPerSecond;

            long baseTicks = (nsMod * tickMod + PerformanceCounter.TicksPerSecond - 1) / NanosecondsPerSecond;
            return (nsDiv * tickDiv) * NanosecondsPerSecond + nsDiv * tickMod + nsMod * tickDiv + baseTicks;
        }

        public static long ConvertGuestTicksToNanoseconds(long ticks)
        {
            return (long)Math.Ceiling(ticks * (1000000000.0 / KernelConstants.CounterFrequency));
        }

        public static long ConvertHostTicksToTicks(long time)
        {
            return (long)((time / (double)PerformanceCounter.TicksPerSecond) * KernelConstants.CounterFrequency);
        }

        // TODO: Remove when Horizon becomes persistent
        public static void Clear()
        {
            lock (KCriticalSection.Lock)
            {
                _waitingObjects.Clear();
            }
        }

        // TODO: Remove when Horizon becomes persistent
        public static void Dispose()
        {
            _keepRunning = false;
            _waitEvent?.Signal();
        }
    }
}
