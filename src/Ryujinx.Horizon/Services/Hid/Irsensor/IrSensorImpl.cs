using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory;

namespace Ryujinx.Horizon.Services.Hid.Irsensor
{
    public class IrSensorImpl
    {
        private readonly SharedMemoryStorage _irSensorStorage;

        public KSharedMemory IrSensorSharedMem { get; private set; }

        internal IrSensorImpl(ulong pa)
        {
            KPageList irPageList = new();
            irPageList.AddRange(pa, HidService.IrSensorSize / KPageTableBase.PageSize);
            
            _irSensorStorage = new SharedMemoryStorage(irPageList);

            IrSensorSharedMem = new KSharedMemory(_irSensorStorage, 0, 0, KMemoryPermission.Read);
        }
    }
}
