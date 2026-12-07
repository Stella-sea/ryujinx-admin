using Ryujinx.Horizon.Sdk.Notification.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Notification.Server
{
    interface INotificationServicesForApplication : IServiceObject
    {
        public NotificationResult ListAlarmSettings(out int count, Span<AlarmSetting> alarmSettings);
        public NotificationResult Intialize(ulong pid, ulong pidReserved);
    }
}
