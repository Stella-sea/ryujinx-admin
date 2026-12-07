using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IStorage : IServiceObject
    {
        internal bool IsReadOnly { get; }
        internal byte[] Data { get; }
        
        public AmResult Open(out IStorageAccessor storageAccessor);
    }
}
