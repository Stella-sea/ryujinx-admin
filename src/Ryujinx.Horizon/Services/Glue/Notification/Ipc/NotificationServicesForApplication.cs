using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Notification;
using Ryujinx.Horizon.Sdk.Notification.Server;
using Ryujinx.Horizon.Sdk.Notification.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Glue.Notification.Ipc
{
    partial class NotificationServicesForApplication : INotificationServicesForApplication
    {
        [CmifCommand(520)] // 9.0.0+
        // ListAlarmSettings() -> (s32 count, buffer<nn::time::LocationName, 6>)
        public NotificationResult ListAlarmSettings(out int count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<AlarmSetting> alarmSettings)
        {
            // TO-DO: Currently just returns 0.
            count = 0;
            
            Logger.Stub?.PrintStub(LogClass.ServiceNotification);
            
            return NotificationResult.Success;
        }

        [CmifCommand(1000)] // 9.0.0+
        // Initialize(PID-descriptor, u64 pid_reserved)
        public NotificationResult Intialize([ClientProcessId] ulong pid, ulong pidReserved)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNotification, new { pid });
            
            return NotificationResult.Success;
        }
    }
}
