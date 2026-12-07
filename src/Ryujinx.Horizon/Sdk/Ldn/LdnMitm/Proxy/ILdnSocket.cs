using System;
using System.Net;

namespace Ryujinx.Horizon.Sdk.Ldn.LdnMitm.Proxy
{
    internal interface ILdnSocket : IDisposable
    {
        bool SendPacketAsync(EndPoint endpoint, byte[] buffer);
        bool Start();
        bool Stop();
    }
}
