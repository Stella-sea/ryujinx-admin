using Ryujinx.Horizon.Sdk.Ldn.Types;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.LdnRyu.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x1, Pack = 1)]
    struct SetAcceptPolicyRequest
    {
        public AcceptPolicy StationAcceptPolicy;
    }
}
