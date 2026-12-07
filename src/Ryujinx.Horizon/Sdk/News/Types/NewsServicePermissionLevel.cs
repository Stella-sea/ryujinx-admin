namespace Ryujinx.Horizon.Sdk.News.Types
{
    enum NewsServicePermissionLevel
    {
        Application = 1 << 0,
        Control = 1 << 1,
        Viewer = 1 << 2,
        Manager = (1 << 3) | Application | Control | Viewer,
        Admin = -1,
    }
}
