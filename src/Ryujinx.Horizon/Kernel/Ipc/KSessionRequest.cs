using Ryujinx.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public class KSessionRequest
    {
        public static readonly ObjectPool<KSessionRequest> RequestPool = new(() => new KSessionRequest());
        
        public KBufferDescriptorTable BufferDescriptorTable { get; private set; }

        public KThread ClientThread {get; private set; }

        public KProcess ServerProcess { get; set; }

        public KWritableEvent AsyncEvent { get; private set; }

        public ulong CustomCmdBuffAddr { get; private set; }
        public ulong CustomCmdBuffSize { get; private set; }

        public KSessionRequest Set(
            ulong customCmdBuffAddr,
            ulong customCmdBuffSize,
            KWritableEvent asyncEvent = null)
        {
            ClientThread = Horizon.CurrentThread;
            CustomCmdBuffAddr = customCmdBuffAddr;
            CustomCmdBuffSize = customCmdBuffSize;
            AsyncEvent = asyncEvent;

            BufferDescriptorTable = BufferDescriptorTable?.Clear() ?? new KBufferDescriptorTable();

            return this;
        }
    }
}
