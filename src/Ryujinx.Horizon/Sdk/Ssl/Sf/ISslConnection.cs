using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Ssl.Sf
{
    interface ISslConnection : IServiceObject
    {
        public SslResult SetSocketDescriptor(int inputFd, out int outputFd);
        public SslResult SetHostName(Span<byte> hostName);
        public SslResult SetVerifyOption(VerifyOption verifyOption);
        public SslResult SetIoMode(IoMode ioMode);
        public SslResult GetSocketDescriptor(out int outputFd);
        public SslResult GetHostName(out int length, Span<byte> hostName);
        public SslResult GetVerifyOption(out VerifyOption verifyOption);
        public SslResult GetIoMode(out IoMode ioMode);
        public SslResult DoHandshake();
        public SslResult DoHandshakeGetServerCert(out int bufferSize, out int certificateCount, Span<byte> certificates);
        public SslResult Read(out int count, Span<byte> buffer);
        public SslResult Write(Span<byte> buffer, out int count);
        public SslResult Pending(out int count);
        public SslResult Peek(out int count, Span<byte> buffer);
        public SslResult Poll(PollEvent pollEvent, uint timeout, out PollEvent returnEvent);
        public SslResult GetVerifyCertError();
        public SslResult GetNeededServerCertBufferSize(out int size);
        public SslResult SetSessionCacheMode(SessionCacheMode sessionCacheMode);
        public SslResult GetSessionCacheMode(out SessionCacheMode sessionCacheMode);
        public SslResult FlushSessionCache();
        public SslResult SetRenegotiationMode(RenegotiationMode renegotiationMode);
        public SslResult GetRenegotiationMode(out RenegotiationMode renegotiationMode);
        public SslResult SetOption(bool value, OptionType option);
        public SslResult GetOption(OptionType option, out bool value);
        public SslResult GetVerifyCertErrors(out int unknown1, out int unknown2, Span<byte> buffer);
        public SslResult GetCipherInfo(int unknown, Span<byte> buffer);
        public SslResult SetNextAlpnProto(Span<byte> buffer);
        public SslResult GetNextAlpnProto(out int length, Span<byte> buffer);
    }
}
