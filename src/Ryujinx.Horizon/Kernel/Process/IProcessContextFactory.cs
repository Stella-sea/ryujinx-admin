using Ryujinx.Memory;

namespace Ryujinx.Horizon.Kernel.Process
{
    public interface IProcessContextFactory
    {
        IProcessContext Create(ulong pid, ulong addressSpaceSize, InvalidAccessHandler invalidAccessHandler, bool for64Bit);
    }
}
