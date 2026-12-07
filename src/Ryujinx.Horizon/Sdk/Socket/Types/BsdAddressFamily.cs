namespace Ryujinx.Horizon.Sdk.Socket.Types
{
    enum BsdAddressFamily : uint
    {
        Unspecified,
        InterNetwork = 2,
        InterNetworkV6 = 28,

        Unknown = uint.MaxValue,
    }
}
