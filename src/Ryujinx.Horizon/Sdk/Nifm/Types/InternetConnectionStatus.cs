using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nifm.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct InternetConnectionStatus
    {
        public InternetConnectionType Type;
        public byte WifiStrength;
        public InternetConnectionState State;
    }
}
