namespace Ryujinx.Horizon.Sdk.Ldn.Types
{
    enum DisconnectReason : uint
    {
        None,
        DisconnectedByUser,
        DisconnectedBySystem,
        DestroyedByUser,
        DestroyedBySystem,
        Rejected,
        SignalLost,
    }
}
