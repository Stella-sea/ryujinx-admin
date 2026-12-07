using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    interface ISaveDataInfoReader : IServiceObject
    {
        public FsResult ReadSaveDataInfo(out long count, Span<byte> buffer);
    }
}
