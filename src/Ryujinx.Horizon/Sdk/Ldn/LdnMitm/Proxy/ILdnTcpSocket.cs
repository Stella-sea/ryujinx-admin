namespace Ryujinx.Horizon.Sdk.Ldn.LdnMitm.Proxy
{
    internal interface ILdnTcpSocket : ILdnSocket
    {
        bool Connect();
        void DisconnectAndStop();
    }
}
