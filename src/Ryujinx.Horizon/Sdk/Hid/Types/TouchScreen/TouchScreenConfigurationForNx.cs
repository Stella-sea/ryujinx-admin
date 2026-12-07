using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hid.Types.TouchScreen
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10, Pack = 0x8)]
    struct TouchScreenConfigurationForNx
    {
        public TouchScreenModeForNx Mode;
    }
}
