namespace Ryujinx.Horizon.Sdk.HosBinder.Types
{
    static class BufferQueue
    {
        public static BufferQueueCore CreateBufferQueue(ulong pid, out BufferQueueProducer producer, out BufferQueueConsumer consumer)
        {
            BufferQueueCore core = new(pid);

            producer = new BufferQueueProducer(core);
            consumer = new BufferQueueConsumer(core);

            return core;
        }
    }
}
