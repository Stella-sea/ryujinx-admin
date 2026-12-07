using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Profile;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Services.Account.Account.Ipc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Ryujinx.Horizon.Sdk.Account.Impl
{
    class ApplicationServiceServer
    {
        readonly AccountPortIndex _servicePort;

        public ApplicationServiceServer(AccountPortIndex servicePort)
        {
            _servicePort = servicePort;
        }

        public AccountResult GetUserCountImpl(out uint count)
        {
            count = (uint)Services.Account.AccountService.AccountManager.GetUserCount();

            return AccountResult.Success;
        }

        public AccountResult GetUserExistenceImpl(Uid userId, out bool exists)
        {
            exists = false;
            
            AccountResult resultCode = CheckUserId(userId);

            if (resultCode != AccountResult.Success)
            {
                return resultCode;
            }

            exists = Services.Account.AccountService.AccountManager.TryGetUser(userId, out _);

            return AccountResult.Success;
        }

        public AccountResult ListAllUsers(Span<Uid> outBuffer)
        {
            return WriteUserList(outBuffer, Services.Account.AccountService.AccountManager.GetAllUsers());
        }

        public AccountResult ListOpenUsers(Span<Uid> outBuffer)
        {
            return WriteUserList(outBuffer, Services.Account.AccountService.AccountManager.GetOpenedUsers());
        }

        private AccountResult WriteUserList(Span<Uid> outBuffer, List<UserProfile> profiles)
        {
            if (outBuffer.Length == 0)
            {
                return AccountResult.InvalidBuffer;
            }
            
            outBuffer.Fill(default);

            for (int i = 0; i < profiles.Count; i++)
            {
                UserProfile userProfile = profiles[i];
                if (i >= outBuffer.Length)
                {
                    break;
                }

                outBuffer[i] = userProfile.UserId;
            }

            return AccountResult.Success;
        }

        public AccountResult GetLastOpenedUser(out Uid userId)
        {
            userId = Services.Account.AccountService.AccountManager.LastOpenedUser.UserId;

            return AccountResult.Success;
        }

        public AccountResult GetProfile(Uid userId, out IProfile profile)
        {
            profile = default;

            AccountResult resultCode = CheckUserId(userId);

            if (resultCode != AccountResult.Success)
            {
                return resultCode;
            }

            if (!Services.Account.AccountService.AccountManager.TryGetUser(userId, out UserProfile userProfile))
            {
                Logger.Warning?.Print(LogClass.ServiceAcc, $"User 0x{userId} not found!");

                return AccountResult.UserNotFound;
            }

            profile = new Services.Account.Account.Ipc.Profile(userProfile);

            // Doesn't occur in our case.
            // return ResultCode.NullObject;

            return AccountResult.Success;
        }

        public AccountResult IsUserRegistrationRequestPermitted(out bool isPermitted)
        {
            // TODO: Check accuracy with real service, this might be outdated
            isPermitted = _servicePort != AccountPortIndex.SystemEx;

            return AccountResult.Success;
        }

        public AccountResult TrySelectUserWithoutInteraction(bool isNetworkServiceAccountRequired, out Uid userId)
        {
            userId = default;
            
            if (Services.Account.AccountService.AccountManager.GetUserCount() < 1)
            {
                return AccountResult.UserNotFound;
            }

            if (isNetworkServiceAccountRequired)
            {
                // NOTE: This checks something related to baas (online), and then return an invalid UserId if the check in baas returns an error code.
                //       In our case, we can just log it for now.

                Logger.Stub?.PrintStub(LogClass.ServiceAcc, new { isNetworkServiceAccountRequired });
            }

            // NOTE: As we returned an invalid UserId if there is more than one user earlier, now we can return only the first one.
            userId = Services.Account.AccountService.AccountManager.GetFirst().UserId;

            return AccountResult.Success;
        }

        public AccountResult CheckNetworkServiceAvailabilityAsync(out IAsyncContext asyncContext)
        {
            AsyncExecution asyncExecution = new();

            asyncExecution.Initialize(1000, CheckNetworkServiceAvailabilityAsyncImpl);

            asyncContext = new AsyncContext(asyncExecution);

            // return ResultCode.NullObject if the IAsyncContext pointer is null. Doesn't occur in our case.

            return AccountResult.Success;
        }

        private async Task CheckNetworkServiceAvailabilityAsyncImpl(CancellationToken token)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAcc);

            // TODO: Use a real function instead, with the CancellationToken.
            await Task.CompletedTask;
        }

        public AccountResult StoreSaveDataThumbnail(Uid userId, Span<byte> thumbnailBuffer)
        {
            AccountResult resultCode = CheckUserId(userId);

            if (resultCode != AccountResult.Success)
            {
                return resultCode;
            }

            if (thumbnailBuffer.Length != 0x24000)
            {
                return AccountResult.InvalidBufferSize;
            }

            // NOTE: Account service call nn::fs::WriteSaveDataThumbnailFile().
            // TODO: Store thumbnailBuffer somewhere, in save data 0x8000000000000010 ?

            Logger.Stub?.PrintStub(LogClass.ServiceAcc);

            return AccountResult.Success;
        }

        public AccountResult ClearSaveDataThumbnail(Uid userId)
        {
            AccountResult resultCode = CheckUserId(userId);

            if (resultCode != AccountResult.Success)
            {
                return resultCode;
            }

            /*
            // NOTE: Doesn't occur in our case.
            if (userId == null)
            {
                return ResultCode.InvalidArgument;
            }
            */

            // NOTE: Account service call nn::fs::WriteSaveDataThumbnailFileHeader();
            // TODO: Clear the Thumbnail somewhere, in save data 0x8000000000000010 ?

            Logger.Stub?.PrintStub(LogClass.ServiceAcc);

            return AccountResult.Success;
        }

        public AccountResult ListOpenContextStoredUsers(Span<Uid> outBuffer)
        {
            return WriteUserList(outBuffer, Services.Account.AccountService.AccountManager.GetStoredOpenedUsers());
        }

        public AccountResult ListQualifiedUsers(Span<Uid> outBuffer)
        {
            // TODO: Determine how users are "qualified". We assume all users are "qualified" for now.

            return WriteUserList(outBuffer, Services.Account.AccountService.AccountManager.GetAllUsers());
        }

        public AccountResult CheckUserId(Uid userId)
        {
            if (userId == default)
            {
                return AccountResult.NullArgument;
            }

            return AccountResult.Success;
        }
    }
}
