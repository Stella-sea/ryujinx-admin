using Ryujinx.Horizon.Sdk.Ldn.LdnRyu.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.Types
{
    /// <remarks>
    /// Advertise data is appended separately (remaining data in the buffer).
    /// </remarks>
    [StructLayout(LayoutKind.Sequential, Size = 0x13C, Pack = 1)]
    struct CreateAccessPointPrivateRequest
    {
        public SecurityConfig SecurityConfig;
        public SecurityParameter SecurityParameter;
        public UserConfig UserConfig;
        public NetworkConfig NetworkConfig;
        public AddressList AddressList;

        public RyuNetworkConfig RyuNetworkConfig;
    }
}
