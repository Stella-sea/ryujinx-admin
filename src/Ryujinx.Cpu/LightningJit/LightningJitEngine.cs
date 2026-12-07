using ARMeilleure.Memory;

namespace Ryujinx.Cpu.LightningJit
{
    public class LightningJitEngine : ICpuEngine
    {
        /// <inheritdoc/>
        public ICpuContext CreateCpuContext(IMemoryManager memoryManager, bool for64Bit)
        {
            return new LightningJitCpuContext(memoryManager, for64Bit);
        }
    }
}
