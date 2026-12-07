namespace Ryujinx.Horizon.Kernel.Threading
{
    public enum SignalType
    {
        Signal = 0,
        SignalAndIncrementIfEqual = 1,
        SignalAndModifyIfEqual = 2,
    }
}
