using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Account.Types;
using System;
using System.Text;

namespace Ryujinx.Horizon.Sdk.Account.Impl
{
    class ProfileServer
    {
        private readonly UserProfile _profile;

        public ProfileServer(UserProfile profile)
        {
            _profile = profile;
        }

        public AccountResult Get(out ProfileBase profile, Span<UserData> buffer)
        {
            buffer.Fill(default);

            // TODO: Determine the struct.
            UserData userData = new() { IconId = 1, IconBackgroundColorId = 1 };
            buffer[0] = userData;

            Logger.Stub?.PrintStub(LogClass.ServiceAcc);

            return GetBase(out profile);
        }

        public AccountResult GetBase(out ProfileBase profile)
        {
            profile = new ProfileBase
            {
                UserId = _profile.UserId, 
                Timestamp = _profile.LastModifiedTimestamp
            };
            
            byte[] username = StringUtils.GetFixedLengthBytes(_profile.Name, 0x20, Encoding.UTF8);

            username.AsSpan().CopyTo(profile.NickName.AsSpan());

            return AccountResult.Success;
        }

        public AccountResult GetImageSize(out uint size)
        {
            size = (uint)_profile.Image.Length;

            return AccountResult.Success;
        }

        public AccountResult LoadImage(out uint size, Span<byte> image)
        {
            size = 0;
            
            if (_profile.Image.Length > image.Length)
            {
                return AccountResult.InvalidBufferSize;
            }
            
            _profile.Image.AsSpan().CopyTo(image);

            size = (uint)_profile.Image.Length;

            return AccountResult.Success;
        }

        public AccountResult Store(ProfileBase profile, Span<UserData> users)
        {
            // TODO: Read the nn::account::profile::ProfileBase and store everything in the savedata.

            Logger.Stub?.PrintStub(LogClass.ServiceAcc, new { profile });

            return AccountResult.Success;
        }

        public AccountResult StoreWithImage(ProfileBase profile, Span<UserData> users, Span<byte> image)
        {
            // TODO: Read the nn::account::profile::ProfileBase and store everything in the savedata.

            Logger.Stub?.PrintStub(LogClass.ServiceAcc, new { profile });

            return AccountResult.Success;
        }
    }
}
