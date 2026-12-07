using System;

namespace Ryujinx.Horizon.Kernel.Threading
{
    [Flags]
    public enum ThreadSchedState : ushort
    {
        LowMask = 0xf,
        HighMask = 0xfff0,
        ForcePauseMask = 0x1f0,

        ProcessPaused = 1 << 4,
        ThreadPaused = 1 << 5,
        DebugPaused = 1 << 6,
        BacktracePaused = 1 << 7,
        InitPaused = 1 << 8,

        Initialized = 0,
        Waiting = 1,
        Runnable = 2,
        Terminated = 3,
    }
}
