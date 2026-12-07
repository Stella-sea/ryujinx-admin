namespace Ryujinx.Horizon.Sdk.Socket.Types
{
    enum BsdSocketType
    {
        Stream = 1,
        Dgram,
        Raw,
        Rdm,
        Seqpacket,

        TypeMask = 0xFFFFFFF,
    }
}
