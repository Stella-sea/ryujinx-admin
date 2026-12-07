using Ryujinx.Audio;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class LibraryAppletCreator : ILibraryAppletCreator
    {
        [CmifCommand(0)]
        // CreateLibraryApplet(u32, u32) -> object<nn::am::service::ILibraryAppletAccessor>
        public ResultCode CreateLibraryApplet(
            AppletId appletId, 
            int libraryAppletMode, 
            out ILibraryAppletAccessor libraryAppletAccessor)
        {
            libraryAppletAccessor = new LibraryAppletAccessor(appletId);

            return ResultCode.Success;
        }

        [CmifCommand(3)] // 20.0.0+
        // CreateLibraryAppletEx(u32, u32, u64) -> object<nn::am::service::ILibraryAppletAccessor>
        public ResultCode CreateLibraryAppletEx(
            AppletId appletId, 
            int libraryAppletMode, 
            uint threadId,
            out ILibraryAppletAccessor libraryAppletAccessor)
        {
            libraryAppletAccessor = new LibraryAppletAccessor(appletId);

            return ResultCode.Success;
        }

        [CmifCommand(10)]
        // CreateStorage(u64) -> object<nn::am::service::IStorage>
        public AmResult CreateStorage(long size, out IStorage storage)
        {
            storage = null;
            
            if (size <= 0)
            {
                return AmResult.ObjectInvalid;
            }

            storage = new Storage(new byte[size]);

            // NOTE: Returns ResultCode.MemoryAllocationFailed if IStorage is null, it doesn't occur in our case.

            return AmResult.Success;
        }

        [CmifCommand(11)]
        // CreateTransferMemoryStorage(b8, u64, handle<copy>) -> object<nn::am::service::IStorage>
        public AmResult CreateTransferMemoryStorage(
            bool isReadOnly,
            long size,
            [CopyHandle] int handle,
            out IStorage storage)
        {
            storage = null;
            
            KTransferMemory transferMem = Horizon.GetCurrentProcess().HandleTable.GetObject<KTransferMemory>(handle);

            if (size <= 0)
            {
                return AmResult.ObjectInvalid;
            }

            byte[] data = new byte[transferMem.Size];

            transferMem.Creator.CpuMemory.Read(transferMem.Address, data);

            Syscall.CloseHandle(handle);

            storage = new Storage(data, isReadOnly);

            return AmResult.Success;
        }

        [CmifCommand(12)] // 2.0.0+
        // CreateHandleStorage(u64, handle<copy>) -> object<nn::am::service::IStorage>
        public AmResult CreateHandleStorage(long size, [CopyHandle] int handle, out IStorage storage)
        {
            storage = null;

            KTransferMemory transferMem = Horizon.GetCurrentProcess().HandleTable.GetObject<KTransferMemory>(handle);

            if (size <= 0)
            {
                return AmResult.ObjectInvalid;
            }

            byte[] data = new byte[transferMem.Size];

            transferMem.Creator.CpuMemory.Read(transferMem.Address, data);

            Syscall.CloseHandle(handle);

            storage = new Storage(data);

            return AmResult.Success;
        }
    }
}
