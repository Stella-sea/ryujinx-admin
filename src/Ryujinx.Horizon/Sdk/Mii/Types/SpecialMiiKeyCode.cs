using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = 4)]
    public struct SpecialMiiKeyCode
    {
        private const uint SpecialMiiMagic = 0xA523B78F;

        public uint RawValue;

        public readonly bool IsEnabledSpecialMii()
        {
            return RawValue == SpecialMiiMagic;
        }
    }
}
