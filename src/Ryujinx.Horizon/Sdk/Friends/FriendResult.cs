namespace Ryujinx.Horizon.Sdk.Friends
{
    enum FriendResult
    {
        ModuleId = 121,
        ErrorCodeShift = 9,

        InvalidArgument = (2 << ErrorCodeShift) | ModuleId,
        InternetRequestDenied = (6 << ErrorCodeShift) | ModuleId,
        NotificationQueueEmpty = (15 << ErrorCodeShift) | ModuleId,
    }
}
