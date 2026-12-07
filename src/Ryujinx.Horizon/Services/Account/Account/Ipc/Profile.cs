using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Impl;
using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class Profile : IProfile
    {
        protected readonly ProfileServer ProfileServer;

        public Profile(UserProfile profile)
        {
            ProfileServer = new ProfileServer(profile);
        }

        [CmifCommand(0)]
        // Get() -> (nn::account::profile::ProfileBase, buffer<nn::account::profile::UserData, 0x1a>)
        public AccountResult Get(
            out ProfileBase profile, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x80)] Span<UserData> users)
        {
            return ProfileServer.Get(out profile, users);
        }

        [CmifCommand(1)]
        // GetBase() -> nn::account::profile::ProfileBase
        public AccountResult GetBase(out ProfileBase profile)
        {
            return ProfileServer.GetBase(out profile);
        }

        [CmifCommand(10)]
        // GetImageSize() -> u32
        public AccountResult GetImageSize(out uint size)
        {
            return ProfileServer.GetImageSize(out size);
        }

        [CmifCommand(11)]
        // LoadImage() -> (u32, buffer<bytes, 6>)
        public AccountResult LoadImage(out uint size, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> image)
        {
            return ProfileServer.LoadImage(out size, image);
        }
    }
}
