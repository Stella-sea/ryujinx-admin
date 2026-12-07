using Ryujinx.Horizon.Sdk.Ns;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Ec
{
    interface IPurchaseEventManager : IServiceObject
    {
        public NsResult SetDefaultDeliveryTarget(ulong pid, Span<byte> buffer);
        public NsResult GetPurchasedEventReadableHandle(out int eventHandle);
        public NsResult PopPurchasedProductInfo(out PurchasedProductInfo productInfo);
    }
}
