using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    interface IStorage : IServiceObject
    {
        public FsResult Read(ulong offset, ulong size, Span<byte> buffer);
        public FsResult GetSize(out long size);
    }
}
