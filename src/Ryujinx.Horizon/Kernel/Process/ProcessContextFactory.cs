using Ryujinx.Horizon.Common;
using Ryujinx.Memory;

namespace Ryujinx.Horizon.Kernel.Process
{
    public class ProcessContextFactory : IProcessContextFactory
    {
        public IProcessContext Create(ulong pid, ulong addressSpaceSize, InvalidAccessHandler invalidAccessHandler, bool for64Bit)
        {
            return new ProcessContext(new AddressSpaceManager(Device.Current.Memory, addressSpaceSize), addressSpaceSize);
        }
    }
}
