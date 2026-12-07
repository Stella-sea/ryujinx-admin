namespace Ryujinx.Horizon.Sdk.Applet
{
    public enum LibraryAppletMode : uint
    {
        AllForeground = 0,
        PartialForeground = 1,
        NoUi = 2,
        PartialForegroundWithIndirectDisplay = 3,
        AllForegroundInitiallyHidden = 4,
    }
}
