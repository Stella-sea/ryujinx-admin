using Ryujinx.Horizon.Sdk.Ssl.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;

namespace Ryujinx.Horizon.Services.Ssl.Ipc
{
    partial class SslContextForSystem : SslContext, ISslContextForSystem
    {
        public SslContextForSystem(ulong processId, SslVersion sslVersion) : base(processId, sslVersion) { }
    }
}
