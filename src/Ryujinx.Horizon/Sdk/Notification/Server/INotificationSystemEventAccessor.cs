using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Notification.Server
{
    interface INotificationSystemEventAccessor : IServiceObject
    {
        public NotificationResult GetSystemEvent(out int eventHandle);
    }
}
