using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Notification.Server
{
    interface INotificationServices : IServiceObject
    {
        public NotificationResult GetNotificationCount(out uint count);
        public NotificationResult GetNotificationSendingNotifier(out INotificationSystemEventAccessor notificationSystemEventAccessor);
    }
}
