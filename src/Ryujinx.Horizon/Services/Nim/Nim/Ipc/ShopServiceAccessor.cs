using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Nim.Detail;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Nim.Nim.Ipc
{
    partial class ShopServiceAccessor : IShopServiceAccessor, IDisposable
    {
        private SystemEventType _event;

        public ShopServiceAccessor()
        {
            Os.CreateSystemEvent(out _event, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        [CmifCommand(0)]
        // CreateAsyncInterface(u64) -> (handle<copy>, object<nn::ec::IShopServiceAsync>)
        public NimResult CreateAsyncInterface(ulong unknown, [CopyHandle] out int eventHandle, out IShopServiceAsync service)
        {
            service = new ShopServiceAsync();

            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _event);

            Logger.Stub?.PrintStub(LogClass.ServiceNim);

            return NimResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _event);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
