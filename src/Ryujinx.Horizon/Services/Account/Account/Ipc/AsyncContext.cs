using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class AsyncContext : IAsyncContext
    {
        protected readonly AsyncExecution AsyncExecution;

        public AsyncContext(AsyncExecution asyncExecution)
        {
            AsyncExecution = asyncExecution;
        }

        [CmifCommand(0)]
        // GetSystemEvent() -> handle<copy>
        public AccountResult GetSystemEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref AsyncExecution.SystemEvent);

            // if (context.Process.HandleTable.GenerateHandle(AsyncExecution.SystemEvent.ReadableEvent, out int systemEventHandle) != Result.Success)
            // {
            //     throw new InvalidOperationException("Out of handles!");
            // }
            //
            // context.Response.HandleDesc = IpcHandleDesc.MakeCopy(systemEventHandle);

            return AccountResult.Success;
        }

        [CmifCommand(1)]
        // Cancel()
        public AccountResult Cancel()
        {
            if (!AsyncExecution.IsInitialized)
            {
                return AccountResult.AsyncExecutionNotInitialized;
            }

            if (AsyncExecution.IsRunning)
            {
                AsyncExecution.Cancel();
            }

            return AccountResult.Success;
        }

        [CmifCommand(2)]
        // HasDone() -> b8
        public AccountResult HasDone(out bool hasDone)
        {
            hasDone = false;
            
            if (!AsyncExecution.IsInitialized)
            {
                return AccountResult.AsyncExecutionNotInitialized;
            }

            int handle = Os.GetReadableHandleOfSystemEvent(ref AsyncExecution.SystemEvent);
            KReadableEvent readableEvent = Horizon.GetCurrentProcess().HandleTable.GetObject<KReadableEvent>(handle);
            hasDone = readableEvent.IsSignaled();

            return AccountResult.Success;
        }

        [CmifCommand(3)]
        // GetResult()
        public AccountResult GetResult()
        {
            if (!AsyncExecution.IsInitialized)
            {
                return AccountResult.AsyncExecutionNotInitialized;
            }
            
            int handle = Os.GetReadableHandleOfSystemEvent(ref AsyncExecution.SystemEvent);
            KReadableEvent readableEvent = Horizon.GetCurrentProcess().HandleTable.GetObject<KReadableEvent>(handle);

            if (!readableEvent.IsSignaled())
            {
                return AccountResult.Unknown41;
            }

            return AccountResult.Success;
        }
    }
}
