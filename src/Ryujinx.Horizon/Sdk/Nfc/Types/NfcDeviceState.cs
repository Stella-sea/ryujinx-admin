namespace Ryujinx.Horizon.Sdk.Nfc.Types
{
    public enum NfcDeviceState
    {
        Initialized = 0,
        SearchingForTag = 1,
        TagFound = 2,
        TagRemoved = 3,
        TagMounted = 4,
    }
}
