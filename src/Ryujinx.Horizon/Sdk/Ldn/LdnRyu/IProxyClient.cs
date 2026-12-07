namespace Ryujinx.Horizon.Sdk.Ldn.LdnRyu
{
    interface IProxyClient
    {
        bool SendAsync(byte[] buffer);
    }
}
