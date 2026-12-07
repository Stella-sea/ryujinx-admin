using Ryujinx.Common.Logging;
using Ryujinx.HLE.HOS.Applets.Browser;
using Ryujinx.HLE.HOS.Applets.Cabinet;
using Ryujinx.HLE.HOS.Applets.Controller;
using Ryujinx.HLE.HOS.Applets.Dummy;
using Ryujinx.HLE.HOS.Applets.Error;
using Ryujinx.HLE.HOS.Applets.PlayerSelect;
using Ryujinx.HLE.HOS.Applets.SoftwareKeyboard;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Applet;

namespace Ryujinx.HLE.HOS.Applets
{
    class AppletCreator : IAppletCreator
    {
        public IApplet Create(AppletId applet)
        {
            switch (applet)
            {
                case AppletId.LibraryAppletController:
                    return new ControllerApplet();
                case AppletId.LibraryAppletError:
                    return new ErrorApplet();
                case AppletId.LibraryAppletPlayerSelect:
                    return new PlayerSelectApplet();
                case AppletId.LibraryAppletSwkbd:
                    return new SoftwareKeyboardApplet();
                case AppletId.LibraryAppletWeb:
                case AppletId.LibraryAppletShop:
                case AppletId.LibraryAppletOfflineWeb:
                    return new BrowserApplet();
                case AppletId.LibraryAppletMiiEdit:
                    Logger.Warning?.Print(LogClass.Application, $"Please use the Mii Editor inside Actions/Tools");
                    return new DummyApplet();
                case AppletId.LibraryAppletCabinet:
                    return new CabinetApplet();
            }

            Logger.Warning?.Print(LogClass.Application, $"Applet {applet} not implemented!");
            return new DummyApplet();
        }
    }
}
