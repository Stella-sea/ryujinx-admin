using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Friends;
using Ryujinx.Horizon.Sdk.Friends.Detail.Ipc;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Friends.Ipc
{
    partial class ServiceCreator : IServiceCreator
    {
        private readonly NotificationEventHandler _notificationEventHandler;
        private readonly FriendsServicePermissionLevel _permissionLevel;

        public ServiceCreator(NotificationEventHandler notificationEventHandler, FriendsServicePermissionLevel permissionLevel)
        {
            _notificationEventHandler = notificationEventHandler;
            _permissionLevel = permissionLevel;
        }

        [CmifCommand(0)]
        public Result CreateFriendService(out IFriendService friendService)
        {
            friendService = new FriendService(_permissionLevel);

            return Result.Success;
        }

        [CmifCommand(1)] // 2.0.0+
        public Result CreateNotificationService(out INotificationService notificationService, Uid userId)
        {
            if (userId == default)
            {
                notificationService = null;

                return (Result)FriendResult.InvalidArgument;
            }

            notificationService = new NotificationService(_notificationEventHandler, userId, _permissionLevel);

            return Result.Success;
        }

        [CmifCommand(2)] // 4.0.0+
        public Result CreateDaemonSuspendSessionService(out IDaemonSuspendSessionService daemonSuspendSessionService)
        {
            daemonSuspendSessionService = new DaemonSuspendSessionService();

            return Result.Success;
        }
    }
}
