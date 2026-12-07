using Ryujinx.Horizon.Sdk.Nfc.Nfp;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nfc.Detail
{
    interface IUserManager : IServiceObject
    {
        public NfpResult CreateUserInterface(out Nfp.Detail.IUser service);
    }
}
