using Ryujinx.Horizon.Sdk.Nfc;
using Ryujinx.Horizon.Sdk.Nfc.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfc
{
    partial class SystemManager : ISystemManager
    {
        [CmifCommand(0)]
        // CreateSystemInterface() -> object<nn::nfc::detail::ISystem>
        public NfcResult CreateSystemInterface(out ISystem service)
        {
            service = new System();

            return NfcResult.Success;
        }
    }
}
