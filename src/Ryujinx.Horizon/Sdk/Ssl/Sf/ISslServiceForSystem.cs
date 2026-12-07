using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Ssl.Sf
{
    interface ISslServiceForSystem : ISslService
    {
        public SslResult CreateContextForSystem(SslVersion sslVersion, ulong pid, ulong pidPlaceholder, out ISslContextForSystem sslContext);
        public SslResult SetThreadCoreMask(ulong mask);
        public SslResult GetThreadCoreMask(out ulong mask);
        public SslResult VerifySignature(Span<byte> unknown1, Span<byte> unknown2, Span<byte> unknown3, uint unknown4);
    }
}
