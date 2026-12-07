using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Notification;
using Ryujinx.Horizon.Sdk.Notification.Server;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Glue.Notification.Ipc
{
    partial class NotificationSystemEventAccessor : INotificationSystemEventAccessor, IDisposable
    {

        private SystemEventType _notifierEvent;

        public NotificationSystemEventAccessor()
        {
            Os.CreateSystemEvent(out _notifierEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
            
        }

        [CmifCommand(0)] // 9.0.0+
        // GetNotificationSendingNotifier() -> handle<copy>
        public NotificationResult GetSystemEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _notifierEvent);
            
            return NotificationResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _notifierEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
