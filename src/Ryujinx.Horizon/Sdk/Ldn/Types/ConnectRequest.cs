using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ldn.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x4FC)]
    struct ConnectRequest
    {
        public SecurityConfig SecurityConfig;
        public UserConfig UserConfig;
        public uint LocalCommunicationVersion;
        public uint OptionUnknown;
        public NetworkInfo NetworkInfo;
    }
}
