namespace Ryujinx.Horizon.Sdk.Socket.Resolver.Types
{
    enum NetDbError
    {
        Internal = -1,
        Success,
        HostNotFound,
        TryAgain,
        NoRecovery,
        NoData,
        NoAddress = NoData,
    }
}
