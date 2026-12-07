namespace Ryujinx.Horizon.Kernel.SupervisorCall
{
    public enum CodeMemoryOperation : uint
    {
        Map,
        MapToOwner,
        Unmap,
        UnmapFromOwner,
    };
}
