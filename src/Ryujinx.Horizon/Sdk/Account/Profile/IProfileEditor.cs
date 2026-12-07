using Ryujinx.Horizon.Sdk.Account.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Account.Profile
{
    interface IProfileEditor : IProfile
    {
        public AccountResult Store(ProfileBase profile, Span<UserData> users);
        public AccountResult StoreWithImage(ProfileBase profile, Span<UserData> users,  Span<byte> image);
    }
}
