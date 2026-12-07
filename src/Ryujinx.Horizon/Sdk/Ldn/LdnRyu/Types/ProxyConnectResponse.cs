using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.LdnRyu.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10)]
    struct ProxyConnectResponse
    {
        public ProxyInfo Info;
    }
}
