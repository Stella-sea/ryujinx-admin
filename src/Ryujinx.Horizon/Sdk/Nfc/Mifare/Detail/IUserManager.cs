using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nfc.Mifare.Detail
{
    interface IUserManager : IServiceObject
    {
        public MifareResult CreateUserInterface(out IUser service);
    }
}
