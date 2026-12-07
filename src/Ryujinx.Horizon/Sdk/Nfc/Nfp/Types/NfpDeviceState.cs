namespace Ryujinx.Horizon.Sdk.Nfc.Nfp.Types
{
    public enum NfpDeviceState
    {
        Initialized = 0,
        SearchingForTag = 1,
        TagFound = 2,
        TagRemoved = 3,
        TagMounted = 4,
        Unavailable = 5
    }
}
