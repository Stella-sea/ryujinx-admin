using LibHac;
using LibHac.Common;
using LibHac.Sf;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class SaveDataInfoReader : ISaveDataInfoReader, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader> _baseReader;

        public SaveDataInfoReader(ref SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader> baseReader)
        {
            _baseReader = SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader>.CreateMove(ref baseReader);
        }

        [CmifCommand(0)]
        // ReadSaveDataInfo() -> (u64, buffer<unknown, 6>)
        public FsResult ReadSaveDataInfo(
            out long count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            Result result = _baseReader.Get.Read(out count, new OutBuffer(buffer));

            return (FsResult)result.Value;
        }

        public void Dispose()
        {
            _baseReader.Destroy();
        }
    }
}
