using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Ssl;
using Ryujinx.Horizon.Sdk.Ssl.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;

namespace Ryujinx.Horizon.Services.Ssl.Ipc
{
    partial class SslServiceForSystem : SslService, ISslServiceForSystem
    {
        // NOTE: The SSL service is used by games to connect it to various official online services, which we do not intend to support.
        //       In this case it is acceptable to stub all calls of the service.

        [CmifCommand(100)]
        // CreateContextForSystem(nn::ssl::sf::SslVersion, u64 pid_placeholder, pid) -> object<nn::ssl::sf::ISslContextForSystem>
        public SslResult CreateContextForSystem(SslVersion sslVersion, [ClientProcessId] ulong pid, ulong pidPlaceholder, out ISslContextForSystem sslContext)
        {
            // Note: We use ISslContext here instead of ISslContextForSystem class because Ryujinx implements both in one class.
            sslContext = new SslContextForSystem(pid, sslVersion);

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { sslVersion });

            return SslResult.Success;
        }

        [CmifCommand(101)]
        // SetThreadCoreMask(u64 mask)
        public SslResult SetThreadCoreMask(ulong mask)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { mask });

            return SslResult.Success;
        }

        [CmifCommand(102)]
        // GetThreadCoreMask() -> u64
        public SslResult GetThreadCoreMask(out ulong mask)
        {
            mask = 0;
            
            Logger.Stub?.PrintStub(LogClass.ServiceSsl);

            return SslResult.Success;
        }

        [CmifCommand(103)]
        // VerifySignature(buffer<0x5> unknownInput1, buffer<0x5> unknownInput2, buffer<0x5> unknownInput3, buffer<bytes, 5> unknown1)
        public SslResult VerifySignature(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> unknown1, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> unknown2, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> unknown3, 
            uint unknown4)
        {
            // I would log these values like a proper stub, but I genuinely don't know how.
            Logger.Stub?.PrintStub(LogClass.ServiceSsl);

            return SslResult.Success;
        }
    }
}
