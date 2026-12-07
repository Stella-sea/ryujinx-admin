using Ryujinx.Memory;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostProfGpu
{
    class NvHostProfGpuDeviceFile : NvDeviceFile
    {
        public NvHostProfGpuDeviceFile(IVirtualMemoryManager memory, ulong owner) : base(owner) { }

        public override void Close() { }
    }
}
