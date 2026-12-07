using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail
{
    interface ISystemManager : IServiceObject
    {
        public NfpResult CreateSystemInterface(out ISystem service);
    }
}
