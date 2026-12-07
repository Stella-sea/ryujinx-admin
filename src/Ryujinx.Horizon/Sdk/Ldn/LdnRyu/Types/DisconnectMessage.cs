using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.LdnRyu.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x4)]
    struct DisconnectMessage
    {
        public uint DisconnectIP;
    }
}
