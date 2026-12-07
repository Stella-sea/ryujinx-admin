using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Results;

namespace Ryujinx.Horizon.Kernel.Threading
{
    public sealed class KWritableEvent : KAutoObject
    {
        private readonly KEvent _parent;

        public KWritableEvent(KEvent parent)
        {
            _parent = parent;
        }

        public void Signal()
        {
            _parent.ReadableEvent.Signal();
        }

        public Result Clear()
        {
            return _parent.ReadableEvent.Clear();
        }
    }
}
