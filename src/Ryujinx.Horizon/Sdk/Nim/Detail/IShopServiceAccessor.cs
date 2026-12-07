using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nim.Detail
{
    interface IShopServiceAccessor : IServiceObject
    {
        public NimResult CreateAsyncInterface(ulong unknown, out int eventHandle, out IShopServiceAsync service);
    }
}
