using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfp
{
    partial class SystemManager : ISystemManager
    {
        [CmifCommand(0)]
        // CreateSystemInterface() -> object<nn::nfp::detail::ISystem>
        public NfpResult CreateSystemInterface(out ISystem service)
        {
            service = new System();

            return NfpResult.Success;
        }
    }
}
