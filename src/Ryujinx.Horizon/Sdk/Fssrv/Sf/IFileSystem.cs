using LibHac.Common;
using Ryujinx.Horizon.Sdk.Sf;
using System;
using FileSystemAttribute = LibHac.Fs.Fsa.FileSystemAttribute;
using FileTimeStampRaw = LibHac.Fs.FileTimeStampRaw;
using Path = LibHac.FsSrv.Sf.Path;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    public interface IFileSystem : IServiceObject
    {
        SharedRef<LibHac.FsSrv.Sf.IFileSystem> GetBaseFileSystem();
        
        public FsResult CreateFile(uint createOption, ulong size, Span<Path> path);
        public FsResult DeleteFile(Span<Path> path);
        public FsResult CreateDirectory(Span<Path> path);
        public FsResult DeleteDirectory(Span<Path> path);
        public FsResult DeleteDirectoryRecursively(Span<Path> path);
        public FsResult RenameFile(Span<Path> oldPath, Span<Path> newPath);
        public FsResult RenameDirectory(Span<Path> oldPath, Span<Path> newPath);
        public FsResult GetEntryType(Span<Path> path, out uint entryType);
        public FsResult OpenFile(uint mode, Span<Path> path, out IFile file);
        public FsResult OpenDirectory(uint flags, Span<Path> path, out IDirectory directory);
        public FsResult Commit();
        public FsResult GetFreeSpaceSize(Span<Path> path, out long freeSpace);
        public FsResult GetTotalSpaceSize(Span<Path> path, out long totalSpace);
        public FsResult CleanDirectoryRecursively(Span<Path> path);
        public FsResult GetFileTimeStampRaw(Span<Path> path, out FileTimeStampRaw timestamp);
        public FsResult GetFileSystemAttribute(out FileSystemAttribute attribute);
    }
}
