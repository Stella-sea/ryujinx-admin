using Ryujinx.Horizon.Sdk.Ec;
using Ryujinx.Horizon.Sdk.Ns;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Aocsrv.Detail
{
    interface IAddOnContentManager : IServiceObject
    {
        public NsResult CountAddOnContent(ulong pid, out uint count);
        public NsResult ListAddOnContent(uint startIndex, uint bufferSize, ulong pid, out uint count, Span<uint> buffer);
        public NsResult GetAddOnContentBaseId(ulong pid, out ulong baseId);
        public NsResult PrepareAddOnContent(uint index, ulong pid);
        public NsResult GetAddOnContentListChangedEvent(out int eventHandle);
        public NsResult GetAddOnContentLostErrorCode(out ulong lostErrorCode);
        public NsResult GetAddOnContentListChangedEventWithProcessId(ulong pid, out int eventHandle);
        public NsResult NotifyMountAddOnContent(ulong pid, ulong titleId);
        public NsResult NotifyUnmountAddOnContent(ulong pid, ulong titleId);
        public NsResult CheckAddOnContentMountStatus(ulong pid);
        public NsResult CreateEcPurchasedEventManager(out IPurchaseEventManager purchaseEventManager);
        public NsResult CreatePermanentEcPurchasedEventManager(out IPurchaseEventManager purchaseEventManager);
        public NsResult CreateContentsServiceManager(out IContentsServiceManager contentsServiceManager);
    }
}
