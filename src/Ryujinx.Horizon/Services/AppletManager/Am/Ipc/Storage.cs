using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class Storage : IStorage
    {
        public bool IsReadOnly { get; private set; }
        public byte[] Data { get; private set; }

        public Storage(byte[] data, bool isReadOnly = false)
        {
            IsReadOnly = isReadOnly;
            Data = data;
        }

        [CmifCommand(0)]
        // Open() -> object<nn::am::service::IStorageAccessor>
        public AmResult Open(out IStorageAccessor storageAccessor)
        {
            storageAccessor = new StorageAccessor(this);

            return AmResult.Success;
        }
    }
}
