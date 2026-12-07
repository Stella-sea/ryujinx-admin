using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Visrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x60)]
    public struct DisplayInfo
    {
        public DisplayName Name;
        public bool LayerLimitEnabled;
        public Array7<byte> Padding;
        public ulong LayerLimitMax;
        public ulong Width;
        public ulong Height;
    }
}
