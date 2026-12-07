using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Visrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x60)]
    public struct DisplayModeInfo
    {
        public uint Width;
        public uint Height;
        public float RefreshRate; // This is just a guess
        public uint Unknown;
    }
}
