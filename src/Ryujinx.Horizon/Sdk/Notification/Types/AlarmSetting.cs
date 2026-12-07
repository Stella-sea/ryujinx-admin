using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Notification.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x40)]
    public struct AlarmSetting
    {
        private ushort _alarmSettingId;
        private byte _type;
        private bool _muted;
        private uint _padding1;
        private UInt128 _uid;
        private ulong _applicationId;
        private ulong _padding2;
        private AlarmSchedule _alarmSchedule;
    }
}
