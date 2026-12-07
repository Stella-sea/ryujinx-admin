namespace Ryujinx.Horizon.Kernel.Threading
{
    public class KEvent
    {
        public KReadableEvent ReadableEvent { get; private set; }
        public KWritableEvent WritableEvent { get; private set; }

        public KEvent()
        {
            ReadableEvent = new KReadableEvent();
            WritableEvent = new KWritableEvent(this);
        }
    }
}
