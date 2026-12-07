using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Ec;
using Ryujinx.Horizon.Sdk.Ns;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Ns.Aoc.Ipc
{
    partial class PurchaseEventManager : IPurchaseEventManager, IDisposable
    {
        private SystemEventType _purchasedEvent;

        public PurchaseEventManager()
        {
            Os.CreateSystemEvent(out _purchasedEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        [CmifCommand(0)]
        // SetDefaultDeliveryTarget(pid, buffer<bytes, 5> unknown)
        public NsResult SetDefaultDeliveryTarget([ClientProcessId] ulong pid, [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {

            // NOTE: Service uses the pid to call arp:r GetApplicationLaunchProperty and store it in internal field.
            //       Then it seems to use the buffer content and compare it with a stored linked instrusive list.
            //       Since we don't support purchase from eShop, we can stub it.

            Logger.Stub?.PrintStub(LogClass.ServiceNs);

            return NsResult.Success;
        }

        [CmifCommand(2)]
        // GetPurchasedEventReadableHandle() -> handle<copy, event>
        public NsResult GetPurchasedEventReadableHandle([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _purchasedEvent);

            return NsResult.Success;
        }

        [CmifCommand(3)]
        // PopPurchasedProductInfo(nn::ec::detail::PurchasedProductInfo)
        public NsResult PopPurchasedProductInfo(out PurchasedProductInfo productInfo)
        {
            productInfo = default;

            // NOTE: Service finds info using internal array then convert it into nn::ec::detail::PurchasedProductInfo.
            //       Returns 0x320A4 if the internal array size is null.
            //       Since we don't support purchase from eShop, we can stub it.

            Logger.Debug?.PrintStub(LogClass.ServiceNs); // NOTE: Uses Debug to avoid spamming.

            return NsResult.NoPurchasedProductInfoAvailable;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _purchasedEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
