namespace Ryujinx.Horizon.Sdk.Ssl.Types
{
    enum PollEvent : uint
    {
        Read = 1 << 0,
        Write = 1 << 1,
        Except = 1 << 2
    }
}
