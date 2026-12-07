using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Notification.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x18)]
    public struct AlarmSchedule
    {
        private Array10<byte> _padding;
        private Array7<ushort> _alarmSchedules;
    }
}
