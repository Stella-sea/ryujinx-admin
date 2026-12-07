using Ryujinx.Audio;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IStorageAccessor : IServiceObject
    {
        public ResultCode GetSize(out ulong size);
        public AmResult Write(ulong writePosition, Span<byte> buffer);
        public AmResult Read(ulong readPosition, Span<byte> buffer);
    }
}
