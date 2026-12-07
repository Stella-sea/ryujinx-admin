using Ryujinx.Horizon.Sdk.Applet;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Sdk.Am.Types
{
    public class AppletStandalone
    {
        public AppletId AppletId;
        public LibraryAppletMode LibraryAppletMode;
        public Queue<byte[]> InputData;

        public AppletStandalone()
        {
            InputData = new Queue<byte[]>();
        }
    }
}
