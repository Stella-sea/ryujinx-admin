namespace Ryujinx.Horizon.Sdk.Ssl.Types
{
    enum TrustedCertStatus : uint
    {
        Removed,
        EnabledTrusted,
        EnabledNotTrusted,
        Revoked,

        Invalid = uint.MaxValue,
    }
}
