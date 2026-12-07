using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail
{
    interface IDebugManager : IServiceObject
    {
        public NfpResult CreateDebugInterface(out IDebug service);
    }
}
