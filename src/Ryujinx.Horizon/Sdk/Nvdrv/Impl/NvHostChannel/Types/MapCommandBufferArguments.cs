using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types
{
    [StructLayout(LayoutKind.Sequential)]
    struct CommandBufferHandle
    {
        public int MapHandle;
        public int MapAddress;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct MapCommandBufferArguments
    {
        public int NumEntries;
        public int DataAddress; // Ignored by the driver.
        public bool AttachHostChDas;
        public byte Padding1;
        public short Padding2;
    }
}
