using Ryujinx.Horizon.Sdk.Account.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Friends.Detail.Ipc
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10, Pack = 0x8)]
    struct SizedNotificationInfo
    {
        public NotificationEventType Type;
        public uint Padding;
        public NetworkServiceAccountId NetworkUserIdPlaceholder;
    }
}
