using LibHac.Common;
using LibHac.Sf;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class Directory : IDirectory, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.IDirectory> _baseDirectory;

        public Directory(ref SharedRef<LibHac.FsSrv.Sf.IDirectory> directory)
        {
            _baseDirectory = SharedRef<LibHac.FsSrv.Sf.IDirectory>.CreateMove(ref directory);
        }

        [CmifCommand(0)]
        // Read() -> (u64 count, buffer<nn::fssrv::sf::IDirectoryEntry, 6, 0> entries)
        public FsResult Read(
            out long count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseDirectory.Get.Read(out count, new OutBuffer(buffer)).Value;
        }

        [CmifCommand(1)]
        // GetEntryCount() -> u64
        public FsResult GetEntryCount(out long count)
        {
            return (FsResult)_baseDirectory.Get.GetEntryCount(out count).Value;
        }

        public void Dispose()
        {
            _baseDirectory.Destroy();
        }
    }
}
