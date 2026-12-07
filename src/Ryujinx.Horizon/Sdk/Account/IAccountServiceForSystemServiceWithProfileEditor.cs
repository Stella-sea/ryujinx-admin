using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;

namespace Ryujinx.Horizon.Sdk.Account
{
    interface IAccountServiceForSystemServiceWithProfileEditor : IAccountServiceForSystemService
    {
        public AccountResult GetProfileEditor(Uid user, out IProfileEditor profileEditor);
    }
}
