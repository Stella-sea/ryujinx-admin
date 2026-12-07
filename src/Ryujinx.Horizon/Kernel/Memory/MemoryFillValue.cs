namespace Ryujinx.Horizon.Kernel.Memory
{
    public enum MemoryFillValue : byte
    {
        Zero = 0,
        Stack = 0x58,
        Ipc = 0x59,
        Heap = 0x5A,
    }
}
