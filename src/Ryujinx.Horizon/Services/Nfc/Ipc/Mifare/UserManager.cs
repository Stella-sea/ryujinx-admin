using Ryujinx.Horizon.Sdk.Nfc.Mifare;
using Ryujinx.Horizon.Sdk.Nfc.Mifare.Detail;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Mifare
{
    partial class UserManager : IUserManager
    {
        public MifareResult CreateUserInterface(out IUser service)
        {
            service = new User();

            return MifareResult.Success;
        }
    }
}
