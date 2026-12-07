using LibHac.Fs;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    public interface IFile : IServiceObject
    {
        public FsResult Read(ReadOption readOption, long offset, long size, out long bytesRead, Span<byte> buffer);
        public FsResult Write(WriteOption writeOption, long offset, long size, Span<byte> buffer);
        public FsResult Flush();
        public FsResult SetSize(long size);
        public FsResult GetSize(out long size);
    }
}
