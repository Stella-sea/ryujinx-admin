using Ryujinx.Horizon.Services.Sockets.Bsd;
using System;

namespace Ryujinx.Horizon.Sdk.Ssl
{
    interface ISslConnectionBase : IDisposable
    {
        int SocketFd { get; }

        ISocket Socket { get; }

        SslResult Handshake(string hostName);

        SslResult GetServerCertificate(string hostname, Span<byte> certificates, out int storageSize, out int certificateCount);

        SslResult Write(out int writtenCount, ReadOnlySpan<byte> buffer);

        SslResult Read(out int readCount, Span<byte> buffer);

        SslResult Peek(out int peekCount, Span<byte> buffer);

        int Pending();
    }
}
