using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public abstract class SystemClockCore
    {
        private readonly SteadyClockCore _steadyClockCore;
        private SystemClockContext _context;
        private bool _isInitialized;
        private SystemClockContextUpdateCallback _systemClockContextUpdateCallback;

        public SystemClockCore(SteadyClockCore steadyClockCore)
        {
            _steadyClockCore = steadyClockCore;
            _context = new SystemClockContext();
            _isInitialized = false;

            _context.SteadyTimePoint.ClockSourceId = steadyClockCore.GetClockSourceId();
            _systemClockContextUpdateCallback = null;
        }

        public virtual SteadyClockCore GetSteadyClockCore()
        {
            return _steadyClockCore;
        }

        public TimeResult GetCurrentTime(out long posixTime)
        {
            posixTime = 0;

            SteadyClockTimePoint currentTimePoint = _steadyClockCore.GetCurrentTimePoint();

            TimeResult result = GetClockContext(out SystemClockContext clockContext);

            if (result == TimeResult.Success)
            {
                result = TimeResult.TimeMismatch;

                if (currentTimePoint.ClockSourceId == clockContext.SteadyTimePoint.ClockSourceId)
                {
                    posixTime = clockContext.Offset + currentTimePoint.TimePoint;

                    result = 0;
                }
            }

            return result;
        }

        public TimeResult SetCurrentTime(long posixTime)
        {
            SteadyClockTimePoint currentTimePoint = _steadyClockCore.GetCurrentTimePoint();

            SystemClockContext clockContext = new()
            {
                Offset = posixTime - currentTimePoint.TimePoint,
                SteadyTimePoint = currentTimePoint,
            };

            TimeResult result = SetClockContext(clockContext);

            if (result == TimeResult.Success)
            {
                result = Flush(clockContext);
            }

            return result;
        }

        public virtual TimeResult GetClockContext(out SystemClockContext context)
        {
            context = _context;

            return TimeResult.Success;
        }

        public virtual TimeResult SetClockContext(SystemClockContext context)
        {
            _context = context;

            return TimeResult.Success;
        }

        protected virtual TimeResult Flush(SystemClockContext context)
        {
            if (_systemClockContextUpdateCallback == null)
            {
                return TimeResult.Success;
            }

            return _systemClockContextUpdateCallback.Update(context);
        }

        public void SetUpdateCallbackInstance(SystemClockContextUpdateCallback systemClockContextUpdateCallback)
        {
            _systemClockContextUpdateCallback = systemClockContextUpdateCallback;
        }

        public void RegisterOperationEvent(KWritableEvent writableEvent)
        {
            _systemClockContextUpdateCallback?.RegisterOperationEvent(writableEvent);
        }

        public TimeResult SetSystemClockContext(SystemClockContext context)
        {
            TimeResult result = SetClockContext(context);

            if (result == TimeResult.Success)
            {
                result = Flush(context);
            }

            return result;
        }

        public bool IsInitialized()
        {
            return _isInitialized;
        }

        public void MarkInitialized()
        {
            _isInitialized = true;
        }

        public bool IsClockSetup()
        {
            TimeResult result = GetClockContext(out SystemClockContext context);

            if (result == TimeResult.Success)
            {
                SteadyClockTimePoint steadyClockTimePoint = _steadyClockCore.GetCurrentTimePoint();

                return steadyClockTimePoint.ClockSourceId == context.SteadyTimePoint.ClockSourceId;
            }

            return false;
        }
    }
}
