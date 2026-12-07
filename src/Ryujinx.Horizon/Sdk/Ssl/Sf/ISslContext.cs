using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Ssl.Sf
{
    interface ISslContext : IServiceObject
    {
        public SslResult CreateConnection(out ISslConnection sslConnection);
        public SslResult GetConnectionCount(out int count);
        public SslResult ImportServerPki(CertificateFormat certificateFormat, Span<byte> certificate, out ulong certificateId);
        public SslResult ImportClientPki(Span<byte> certificate, Span<byte> password, out ulong certificateId);
    }
}
