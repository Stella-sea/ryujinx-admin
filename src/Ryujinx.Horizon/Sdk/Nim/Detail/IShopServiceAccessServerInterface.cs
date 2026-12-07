using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nim.Detail
{
    interface IShopServiceAccessServerInterface : IServiceObject
    {
        public NimResult CreateServerInterface(ulong pid, ulong pidPlaceholder, int transferMemoryHandle, out IShopServiceAccessServer service);
        public NimResult IsLargeResourceAvailable(ulong pid, out bool isLargeResourceAvailable);
        public NimResult CreateServerInterface2(ulong pid, ulong pidPlaceholder, int transferMemoryHandle, out IShopServiceAccessServer service);
    }
}
