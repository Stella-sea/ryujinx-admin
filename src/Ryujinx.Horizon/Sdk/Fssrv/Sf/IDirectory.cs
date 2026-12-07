using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    public interface IDirectory : IServiceObject
    {
        public FsResult Read(out long count, Span<byte> buffer);
        public FsResult GetEntryCount(out long count);
    }
}
