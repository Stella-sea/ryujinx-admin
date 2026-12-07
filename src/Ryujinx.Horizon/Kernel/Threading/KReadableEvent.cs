using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Results;

namespace Ryujinx.Horizon.Kernel.Threading
{
    public sealed class KReadableEvent : KSynchronizationObject
    {
        private bool _signaled;

        public void Signal()
        {
            KCriticalSection.Enter();

            if (!_signaled)
            {
                _signaled = true;

                NotifyAvailable();
            }

            KCriticalSection.Leave();
        }

        public Result Clear()
        {
            _signaled = false;

            return Result.Success;
        }

        public Result ClearIfSignaled()
        {
            Result result;

            KCriticalSection.Enter();

            if (_signaled)
            {
                _signaled = false;

                result = Result.Success;
            }
            else
            {
                result = KernelResult.InvalidState;
            }

            KCriticalSection.Leave();

            return result;
        }

        public override bool IsSignaled()
        {
            return _signaled;
        }
    }
}
