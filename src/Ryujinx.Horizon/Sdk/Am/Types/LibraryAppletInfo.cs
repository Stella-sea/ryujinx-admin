using Ryujinx.Horizon.Sdk.Applet;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Am.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x8)]
    public struct LibraryAppletInfo
    {
        public AppletId AppletId;
        public LibraryAppletMode LibraryAppletMode;
    }
}
