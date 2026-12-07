using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.LdnRyu.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x2)]
    struct PingMessage
    {
        public byte Requester;
        public byte Id;
    }
}
