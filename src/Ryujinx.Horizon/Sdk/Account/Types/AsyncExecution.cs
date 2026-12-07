using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.OsTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Ryujinx.Horizon.Sdk.Account.Types
{
    class AsyncExecution : IDisposable
    {
        private readonly CancellationTokenSource _tokenSource;
        private readonly CancellationToken _token;

        public SystemEventType SystemEvent;
        public bool IsInitialized { get; private set; }
        public bool IsRunning { get; private set; }

        public AsyncExecution()
        {
            Os.CreateSystemEvent(out SystemEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();

            _tokenSource = new CancellationTokenSource();
            _token = _tokenSource.Token;
        }

        public void Initialize(int timeout, Func<CancellationToken, Task> taskAsync)
        {
            KProcess process = Horizon.GetCurrentProcess();
            
            Task.Run(async () =>
            {
                IsRunning = true;

                _tokenSource.CancelAfter(timeout);

                try
                {
                    await taskAsync(_token);
                }
                catch (Exception ex)
                {
                    Logger.Warning?.Print(LogClass.ServiceAcc, $"Exception: {ex.Message}");
                }

                int handle = Os.GetWritableHandleOfSystemEvent(ref SystemEvent);
                KWritableEvent writableEvent = process.HandleTable.GetObject<KWritableEvent>(handle);
                writableEvent.Signal();

                IsRunning = false;
            }, _token);

            IsInitialized = true;
        }

        public void Cancel()
        {
            _tokenSource.Cancel();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref SystemEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
