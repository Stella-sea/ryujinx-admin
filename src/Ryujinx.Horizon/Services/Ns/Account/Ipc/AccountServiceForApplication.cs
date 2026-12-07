using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Account;
using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Detail;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Account.Account.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Ns.Account.Ipc
{
    partial class AccountServiceForApplication : AccountService, IAccountServiceForApplication
    {
        private ApplicationLaunchProperty _applicationLaunchProperty;
        private ApplicationControlProperty _applicationControlProperty;

        public AccountServiceForApplication(AccountPortIndex portIndex) : base(portIndex) { }

        [CmifCommand(100)]
        [CmifCommand(140)] // 6.0.0+
        [CmifCommand(160)] // 13.0.0+
        // InitializeApplicationInfo(u64 pid_placeholder, pid)
        public AccountResult InitializeApplicationInfo([ClientProcessId] ulong pid)
        {
            using ArpApi arp = new();
            Result result = arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);

            if (result == Result.Success)
            {
                arp.GetApplicationLaunchProperty(out _applicationLaunchProperty, applicationInstanceId);
            }
            
            if (result == Result.Success)
            {
                arp.GetApplicationControlProperty(out _applicationControlProperty, applicationInstanceId);
            }

            Logger.Stub?.PrintStub(LogClass.ServiceAcc, new { _applicationLaunchProperty.ApplicationId });

            return AccountResult.Success;
        }

        [CmifCommand(101)]
        // GetBaasAccountManagerForApplication(nn::account::Uid) -> object<nn::account::baas::IManagerForApplication>
        public AccountResult GetBaasAccountManagerForApplication(Uid userId, out IManagerForApplication manager)
        {
            manager = null;
            
            AccountResult resultCode = ApplicationServiceServer.CheckUserId(userId);

            if (resultCode != AccountResult.Success)
            {
                return resultCode;
            }

            manager = new ManagerForApplication(userId);

            // Doesn't occur in our case.
            // return AccountResult.NullObject;

            return AccountResult.Success;
        }

        [CmifCommand(103)] // 4.0.0+
        // CheckNetworkServiceAvailabilityAsync() -> object<nn::account::detail::IAsyncContext>
        public AccountResult CheckNetworkServiceAvailabilityAsync(out IAsyncContext asyncContext)
        {
            AccountResult resultCode = ApplicationServiceServer.CheckNetworkServiceAvailabilityAsync(out asyncContext);

            return resultCode;
        }

        [CmifCommand(110)]
        // StoreSaveDataThumbnail(nn::account::Uid, buffer<bytes, 5>)
        public AccountResult StoreSaveDataThumbnail(Uid userId, [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> image)
        {
            return ApplicationServiceServer.StoreSaveDataThumbnail(userId, image);
        }

        [CmifCommand(111)]
        // ClearSaveDataThumbnail(nn::account::Uid)
        public AccountResult ClearSaveDataThumbnail(Uid userId)
        {
            return ApplicationServiceServer.ClearSaveDataThumbnail(userId);
        }

        [CmifCommand(130)] // 5.0.0+
        // LoadOpenContext(nn::account::Uid) -> object<nn::account::baas::IManagerForApplication>
        public AccountResult LoadOpenContext(Uid userId, out IManagerForApplication manager)
        {
            manager = null;
            
            AccountResult resultCode = ApplicationServiceServer.CheckUserId(userId);

            if (resultCode != AccountResult.Success)
            {
                return resultCode;
            }

            manager = new ManagerForApplication(userId);

            return AccountResult.Success;
        }

        [CmifCommand(60)] // 5.0.0-5.1.0
        [CmifCommand(131)] // 6.0.0+
        // ListOpenContextStoredUsers() -> array<nn::account::Uid, 0xa>
        public AccountResult ListOpenContextStoredUsers([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<Uid> users)
        {
            return ApplicationServiceServer.ListOpenContextStoredUsers(users);
        }

        [CmifCommand(141)] // 6.0.0+
        // ListQualifiedUsers() -> array<nn::account::Uid, 0xa>
        public AccountResult ListQualifiedUsers([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<Uid> users)
        {
            return ApplicationServiceServer.ListQualifiedUsers(users);
        }

        [CmifCommand(150)] // 6.0.0+
        // IsUserAccountSwitchLocked() -> bool
        public AccountResult IsUserAccountSwitchLocked(out bool isLocked)
        {
            isLocked = _applicationControlProperty.UserAccountSwitchLock == ApplicationControlProperty.UserAccountSwitchLockValue.Enable;

            Logger.Stub?.PrintStub(LogClass.ServiceAcc);

            return AccountResult.Success;
        }
    }
}
