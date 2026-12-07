using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Ssl;
using Ryujinx.Horizon.Sdk.Ssl.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Services.Ssl.Ipc
{
    partial class SslService : ISslService
    {
        // NOTE: The SSL service is used by games to connect it to various official online services, which we do not intend to support.
        //       In this case it is acceptable to stub all calls of the service.

        [CmifCommand(0)]
        // CreateContext(nn::ssl::sf::SslVersion, u64 pid_placeholder, pid) -> object<nn::ssl::sf::ISslContext>
        public SslResult CreateContext(SslVersion sslVersion, [ClientProcessId] ulong pid, ulong pidPlaceholder, out ISslContext sslContext)
        {
            sslContext = new SslContext(pid, sslVersion);

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { sslVersion });

            return SslResult.Success;
        }

        [CmifCommand(2)]
        // GetCertificates(buffer<CaCertificateId, 5> ids) -> (u32 certificates_count, buffer<bytes, 6> certificates)
        public SslResult GetCertificates(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<CaCertificateId> ids, 
            out int count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> certificates)
        {
            count = 0;
            
            if (!Ssl.SslService.BuiltInCertificateManager.TryGetCertificates(
                ids,
                out BuiltInCertificateManager.CertStoreEntry[] entries,
                out bool hasAllCertificates,
                out int requiredSize))
            {
                throw new InvalidOperationException();
            }

            if (requiredSize > certificates.Length)
            {
                return SslResult.InvalidCertBufSize;
            }

            int infosCount = entries.Length;

            if (hasAllCertificates)
            {
                infosCount++;
            }
            
            Span<BuiltInCertificateInfo> infos = MemoryMarshal.Cast<byte, BuiltInCertificateInfo>(certificates)[..infosCount];
            Span<byte> certificatesData = certificates[(Unsafe.SizeOf<BuiltInCertificateInfo>() * infosCount)..];

            for (int i = 0; i < entries.Length; i++)
            {
                entries[i].Data.CopyTo(certificatesData);

                infos[i] = new BuiltInCertificateInfo
                {
                    Id = entries[i].Id,
                    Status = entries[i].Status,
                    CertificateDataSize = (ulong)entries[i].Data.Length,
                    CertificateDataOffset = (ulong)(certificates.Length - certificatesData.Length),
                };

                certificatesData = certificatesData[entries[i].Data.Length..];
            }

            if (hasAllCertificates)
            {
                infos[entries.Length] = new BuiltInCertificateInfo
                {
                    Id = CaCertificateId.All,
                    Status = TrustedCertStatus.Invalid,
                    CertificateDataSize = 0,
                    CertificateDataOffset = 0,
                };
            }

            count = entries.Length;

            return SslResult.Success;
        }

        [CmifCommand(3)]
        // GetCertificateBufSize(buffer<CaCertificateId, 5> ids) -> u32 buffer_size;
        public SslResult GetCertificateBufSize([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<CaCertificateId> ids, out int requiredSize)
        {
            if (!Ssl.SslService.BuiltInCertificateManager.TryGetCertificates(ids, out _, out _, out requiredSize))
            {
                throw new InvalidOperationException();
            }

            return SslResult.Success;
        }

        [CmifCommand(5)]
        // SetInterfaceVersion(u32)
        // 1 = 3.0.0+, 2 = 5.0.0+, 3 = 6.0.0+
        public SslResult SetInterfaceVersion(uint interfaceVersion)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { interfaceVersion });

            return SslResult.Success;
        }
    }
}
