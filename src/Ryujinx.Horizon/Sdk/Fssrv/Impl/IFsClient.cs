using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Fssrv.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Fssrv.Impl
{
    public interface IFsClient
    {
        Result QueryMountSystemDataCacheSize(out long size, ulong dataId);
        Result MountSystemData(string mountName, ulong dataId);
        Result OpenFile(out FileHandle handle, string path, OpenMode openMode);
        Result ReadFile(FileHandle handle, long offset, Span<byte> destination);
        Result GetFileSize(out long size, FileHandle handle);
        void CloseFile(FileHandle handle);
        void Unmount(string mountName);
    }
}
