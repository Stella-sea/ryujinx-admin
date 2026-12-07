using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Nim.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Nim.Nim.Ipc
{
    partial class ShopServiceAccessServer : IShopServiceAccessServer
    {
        public ShopServiceAccessServer() { }

        [CmifCommand(0)]
        // CreateAccessorInterface(u8) -> object<nn::ec::IShopServiceAccessor>
        public NimResult CreateAccessorInterface(byte unknown, out IShopServiceAccessor service)
        {
            service = new ShopServiceAccessor();

            Logger.Stub?.PrintStub(LogClass.ServiceNim);

            return NimResult.Success;
        }
    }
}
