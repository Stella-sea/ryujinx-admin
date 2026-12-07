using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfp
{
    partial class DebugManager : IDebugManager
    {
        [CmifCommand(0)]
        // CreateDebugInterface() -> object<nn::nfp::detail::IDebug>
        public NfpResult CreateDebugInterface(out IDebug service)
        {
            service = new Debug();

            return NfpResult.Success;
        }
    }
}
