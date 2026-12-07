using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Ssl;
using Ryujinx.Horizon.Sdk.Ssl.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;
using System.Text;

namespace Ryujinx.Horizon.Services.Ssl.Ipc
{
    partial class SslContext : ISslContext
    {
        protected int ConnectionCount;

        protected readonly ulong ProcessId;
        protected readonly SslVersion SslVersion;
        protected ulong ServerCertificateId;
        protected ulong ClientCertificateId;

        public SslContext(ulong processId, SslVersion sslVersion)
        {
            ProcessId = processId;
            SslVersion = sslVersion;
        }

        [CmifCommand(2)]
        // CreateConnection() -> object<nn::ssl::sf::ISslConnection>
        public SslResult CreateConnection(out ISslConnection sslConnection)
        {
            sslConnection = new SslConnection(ProcessId, SslVersion);

            ConnectionCount++;

            return SslResult.Success;
        }

        [CmifCommand(3)]
        // GetConnectionCount() -> u32 count
        public SslResult GetConnectionCount(out int count)
        {
            count = ConnectionCount;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { _connectionCount = ConnectionCount });

            return SslResult.Success;
        }

        [CmifCommand(4)]
        // ImportServerPki(nn::ssl::sf::CertificateFormat certificateFormat, buffer<bytes, 5> certificate) -> u64 certificateId
        public SslResult ImportServerPki(
            CertificateFormat certificateFormat, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> certificate, 
            out ulong certificateId)
        {
            certificateId = ServerCertificateId++;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { certificateFormat });

            return SslResult.Success;
        }

        [CmifCommand(5)]
        // ImportClientPki(buffer<bytes, 5> certificate, buffer<bytes, 5> ascii_password) -> u64 certificateId
        public SslResult ImportClientPki(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> certificate, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> password, 
            out ulong certificateId)
        {
            string asciiPassword = Encoding.ASCII.GetString(password).Trim('\0');

            certificateId = ClientCertificateId++;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { asciiPassword });

            return SslResult.Success;
        }
    }
}
