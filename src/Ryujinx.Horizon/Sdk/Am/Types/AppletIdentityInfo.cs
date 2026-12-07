using Ryujinx.Horizon.Sdk.Applet;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Am.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10)]
    public struct AppletIdentifyInfo
    {
        public AppletId AppletId;
        public uint Padding;
        public ulong TitleId;
    }
}
