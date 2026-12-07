using Ryujinx.Horizon.Sdk.Socket.Types;
using System;

namespace Ryujinx.Horizon.Services.Sockets.Bsd
{
    public interface IFileDescriptor : IDisposable
    {
        bool Blocking { get; set; }
        int Refcount { get; set; }

        LinuxError Read(out int readSize, Span<byte> buffer);

        LinuxError Write(out int writeSize, ReadOnlySpan<byte> buffer);
    }
}
