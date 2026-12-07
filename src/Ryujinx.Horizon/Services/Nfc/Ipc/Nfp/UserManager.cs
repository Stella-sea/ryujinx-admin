using Ryujinx.Horizon.Sdk.Nfc.Detail;
using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Sf;
using IUser = Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail.IUser;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfp
{
    partial class UserManager : IUserManager
    {
        [CmifCommand(0)]
        // CreateUserInterface() -> object<nn::nfp::detail::IUser>
        public NfpResult CreateUserInterface(out IUser service)
        {
            service = new User();

            return NfpResult.Success;
        }
    }
}
