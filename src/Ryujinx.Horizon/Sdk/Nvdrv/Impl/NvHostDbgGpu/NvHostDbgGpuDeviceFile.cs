using Ryujinx.Memory;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostDbgGpu
{
    class NvHostDbgGpuDeviceFile : NvDeviceFile
    {
        public NvHostDbgGpuDeviceFile(IVirtualMemoryManager memory, ulong owner) : base(owner) { }

        public override void Close() { }
    }
}
