using Ryujinx.Horizon.Sdk.Applet;

namespace Ryujinx.Horizon.Sdk.Am.Types
{
    public interface IAppletCreator
    {
        public IApplet Create(AppletId applet);
    }
}
