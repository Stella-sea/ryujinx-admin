namespace Ryujinx.Horizon.Kernel.Process
{
    public enum ProcessState : byte
    {
        Created = 0,
        CreatedAttached = 1,
        Running = 2,
        Crashed = 3,
        RunningAttached = 4,
        Terminating = 5,
        Terminated = 6,
        DebugSuspended = 7,
    }
}
