namespace Ryujinx.Horizon.Sdk.Ncm.Types
{
    public enum StorageId : byte
    {
        None,
        Host,
        GameCard,
        BuiltInSystem,
        BuiltInUser,
        SdCard,
        Any,
    }
    
    static class StorageIdExtensions 
    {
#pragma warning disable IDE0055 // Disable formatting
        public static LibHac.Ncm.StorageId ToLibHac(this StorageId id) => (LibHac.Ncm.StorageId)id;
#pragma warning restore IDE0055
    }
}
