using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Ssl.Sf
{
    interface ISslService : IServiceObject
    {
        public SslResult CreateContext(SslVersion sslVersion, ulong pid, ulong pidPlaceholder, out ISslContext sslContext);
        public SslResult GetCertificates(Span<CaCertificateId> ids, out int count, Span<byte> certificates);
        public SslResult GetCertificateBufSize(Span<CaCertificateId> ids, out int requiredSize);
        public SslResult SetInterfaceVersion(uint interfaceVersion);
    }
}
