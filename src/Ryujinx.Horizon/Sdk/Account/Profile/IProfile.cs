using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Account.Profile
{
    interface IProfile : IServiceObject
    {
        public AccountResult Get(out ProfileBase profile, Span<UserData> users);
        public AccountResult GetBase(out ProfileBase profile);
        public AccountResult GetImageSize(out uint size);
        public AccountResult LoadImage(out uint size, Span<byte> image);
    }
}
