using Ryujinx.Cpu;
using System;

namespace Ryujinx.Horizon.Common
{
    public interface IDebugger : IDisposable
    {
        public void BreakHandler(IExecutionContext ctx, ulong address, int imm);
        public void StepHandler(IExecutionContext ctx);
    }
}
