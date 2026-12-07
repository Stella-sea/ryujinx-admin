using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public sealed class KClientSession : KSynchronizationObject
    {
        private readonly KSession _parent;

        public KClientSession(KSession parent)
        {
            _parent = parent;
        }

        public Result SendSyncRequest(ulong customCmdBuffAddr = 0, ulong customCmdBuffSize = 0)
        {
            KThread currentThread = Horizon.CurrentThread;

            KSessionRequest request = KSessionRequest.RequestPool.Allocate().Set(customCmdBuffAddr, customCmdBuffSize);

            KCriticalSection.Enter();

            currentThread.SignaledObj = null;
            currentThread.ObjSyncResult = Result.Success;

            Result result = _parent.OnRequest(request);

            KCriticalSection.Leave();

            if (result == Result.Success)
            {
                result = currentThread.ObjSyncResult;
            }

            return result;
        }

        public Result SendAsyncRequest(KWritableEvent asyncEvent, ulong customCmdBuffAddr = 0, ulong customCmdBuffSize = 0)
        {
            KSessionRequest request = KSessionRequest.RequestPool.Allocate().Set(customCmdBuffAddr, customCmdBuffSize, asyncEvent);

            KCriticalSection.Enter();

            Result result = _parent.OnRequest(request);

            KCriticalSection.Leave();

            return result;
        }

        protected override void Destroy()
        {
            _parent.OnClientClosed();
            _parent.Close();
        }
    }
}
