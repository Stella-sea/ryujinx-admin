using LibHac.Common;
using LibHac.Fs;
using LibHac.Sf;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class File : IFile, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.IFile> _baseFile;

        public File(ref SharedRef<LibHac.FsSrv.Sf.IFile> baseFile)
        {
            _baseFile = SharedRef<LibHac.FsSrv.Sf.IFile>.CreateMove(ref baseFile);
        }

        [CmifCommand(0)]
        // Read(u32 readOption, u64 offset, u64 size) -> (u64 out_size, buffer<u8, 0x46, 0> out_buf)
        public FsResult Read(
            ReadOption readOption, 
            long offset, 
            long size, 
            out long bytesRead, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> buffer)
        {
            return (FsResult)_baseFile.Get.Read(out bytesRead, offset, new OutBuffer(buffer), size, readOption).Value;
        }

        [CmifCommand(1)]
        // Write(u32 writeOption, u64 offset, u64 size, buffer<u8, 0x45, 0>)
        public FsResult Write(
            WriteOption writeOption, 
            long offset, 
            long size, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> buffer)
        {
            return (FsResult)_baseFile.Get.Write(offset, new InBuffer(buffer), size, writeOption).Value;
        }

        [CmifCommand(2)]
        // Flush()
        public FsResult Flush()
        {
            return (FsResult)_baseFile.Get.Flush().Value;
        }

        [CmifCommand(3)]
        // SetSize(u64 size)
        public FsResult SetSize(long size)
        {
            return (FsResult)_baseFile.Get.SetSize(size).Value;
        }

        [CmifCommand(4)]
        // GetSize() -> u64 fileSize
        public FsResult GetSize(out long size)
        {
            return (FsResult)_baseFile.Get.GetSize(out size).Value;
        }

        public void Dispose()
        {
            _baseFile.Destroy();
        }
    }
}
