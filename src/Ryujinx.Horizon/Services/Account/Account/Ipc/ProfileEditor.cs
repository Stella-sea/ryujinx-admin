using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class ProfileEditor : Profile, IProfileEditor
    {
        public ProfileEditor(UserProfile profile) : base(profile) { }
        
        [CmifCommand(100)]
        // Store(nn::account::profile::ProfileBase, buffer<nn::account::profile::UserData, 0x19>)
        public AccountResult Store(
            ProfileBase profile, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x80)] Span<UserData> users)
        {
            return ProfileServer.Store(profile, users);
        }

        [CmifCommand(101)]
        // StoreWithImage(nn::account::profile::ProfileBase, buffer<nn::account::profile::UserData, 0x19>, buffer<bytes, 5>)
        public AccountResult StoreWithImage(
            ProfileBase profile, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x80)] Span<UserData> users,  
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> image)
        {
            return ProfileServer.StoreWithImage(profile, users, image);
        }
    }
}
