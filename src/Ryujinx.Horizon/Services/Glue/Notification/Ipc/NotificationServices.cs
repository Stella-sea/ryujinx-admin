using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Notification;
using Ryujinx.Horizon.Sdk.Notification.Server;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Glue.Notification.Ipc
{
    partial class NotificationServices : INotificationServices
    {
        [CmifCommand(1000)] // 9.0.0+
        // GetNotificationCount() -> u32
        public NotificationResult GetNotificationCount(out uint count)
        {
            count = 0;
            
            Logger.Stub?.PrintStub(LogClass.ServiceNotification);
            
            return NotificationResult.Success;
        }

        [CmifCommand(1040)] // 9.0.0+
        // GetNotificationSendingNotifier() -> nn::notification::server::INotificationSystemEventAccessor
        public NotificationResult GetNotificationSendingNotifier(out INotificationSystemEventAccessor notificationSystemEventAccessor)
        {
            notificationSystemEventAccessor = new NotificationSystemEventAccessor();
            
            return NotificationResult.Success;
        }
    }
}
