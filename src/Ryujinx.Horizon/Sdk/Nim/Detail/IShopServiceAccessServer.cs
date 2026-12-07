using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nim.Detail
{
    interface IShopServiceAccessServer : IServiceObject
    {
        public NimResult CreateAccessorInterface(byte unknown, out IShopServiceAccessor service);
    }
}
