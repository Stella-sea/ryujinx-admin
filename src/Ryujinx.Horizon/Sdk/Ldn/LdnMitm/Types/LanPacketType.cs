namespace Ryujinx.Horizon.Sdk.Ldn.LdnMitm.Types
{
    internal enum LanPacketType : byte
    {
        Scan,
        ScanResponse,
        Connect,
        SyncNetwork,
    }
}
