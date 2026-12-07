using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x8)]
    struct ProxyConfig
    {
        public uint ProxyIp;
        public uint ProxySubnetMask;
    }
}
