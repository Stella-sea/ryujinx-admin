using Ryujinx.Horizon.Sdk.Nfc;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail;
using Ryujinx.Horizon.Sdk.Sf;
using IUser = Ryujinx.Horizon.Sdk.Nfc.Detail.IUser;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfc
{
    partial class UserManager : IUserManager
    {
        [CmifCommand(0)]
        // CreateUserInterface() -> object<nn::nfc::detail::IUser>
        public NfcResult CreateUserInterface(out IUser service)
        {
            service = new User();

            return NfcResult.Success;
        }
    }
}
