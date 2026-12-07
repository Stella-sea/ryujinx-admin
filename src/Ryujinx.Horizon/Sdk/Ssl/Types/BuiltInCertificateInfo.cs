namespace Ryujinx.Horizon.Sdk.Ssl.Types
{
    struct BuiltInCertificateInfo
    {
        public CaCertificateId Id;
        public TrustedCertStatus Status;
        public ulong CertificateDataSize;
        public ulong CertificateDataOffset;
    }
}
