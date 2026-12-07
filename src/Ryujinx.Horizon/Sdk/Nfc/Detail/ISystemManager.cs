using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nfc.Detail
{
    interface ISystemManager : IServiceObject
    {
        public NfcResult CreateSystemInterface(out ISystem service);
    }
}
