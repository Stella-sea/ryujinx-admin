using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Detail
{
    interface IUserManager : IServiceObject
    {
        public NfcResult CreateUserInterface(out Nfc.Detail.IUser service);
    }
}
