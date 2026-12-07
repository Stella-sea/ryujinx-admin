using LibHac.Common;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using FileSystemAttribute = LibHac.Fs.Fsa.FileSystemAttribute;
using FileTimeStampRaw = LibHac.Fs.FileTimeStampRaw;
using Path = LibHac.FsSrv.Sf.Path;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class FileSystem : IFileSystem, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.IFileSystem> _fileSystem;

        public FileSystem(ref SharedRef<LibHac.FsSrv.Sf.IFileSystem> provider)
        {
            _fileSystem = SharedRef<LibHac.FsSrv.Sf.IFileSystem>.CreateMove(ref provider);
        }

        public SharedRef<LibHac.FsSrv.Sf.IFileSystem> GetBaseFileSystem()
        {
            return SharedRef<LibHac.FsSrv.Sf.IFileSystem>.CreateCopy(in _fileSystem);
        }

        [CmifCommand(0)]
        // CreateFile(u32 createOption, u64 size, buffer<bytes<0x301>, 0x19, 0x301> path)
        public FsResult CreateFile(
            uint createOption, 
            ulong size, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path)
        {
            return (FsResult)_fileSystem.Get.CreateFile(in path[0], (long)size, (int)createOption).Value;
        }

        [CmifCommand(1)]
        // DeleteFile(buffer<bytes<0x301>, 0x19, 0x301> path)
        public FsResult DeleteFile([Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path)
        {
            return (FsResult)_fileSystem.Get.DeleteFile(in path[0]).Value;
        }

        [CmifCommand(2)]
        // CreateDirectory(buffer<bytes<0x301>, 0x19, 0x301> path)
        public FsResult CreateDirectory([Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path)
        {
            return (FsResult)_fileSystem.Get.CreateDirectory(in path[0]).Value;
        }

        [CmifCommand(3)]
        // DeleteDirectory(buffer<bytes<0x301>, 0x19, 0x301> path)
        public FsResult DeleteDirectory([Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path)
        {
            return (FsResult)_fileSystem.Get.DeleteDirectory(in path[0]).Value;
        }

        [CmifCommand(4)]
        // DeleteDirectoryRecursively(buffer<bytes<0x301>, 0x19, 0x301> path)
        public FsResult DeleteDirectoryRecursively([Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path)
        {
            return (FsResult)_fileSystem.Get.DeleteDirectoryRecursively(in path[0]).Value;
        }

        [CmifCommand(5)]
        // RenameFile(buffer<bytes<0x301>, 0x19, 0x301> oldPath, buffer<bytes<0x301>, 0x19, 0x301> newPath)
        public FsResult RenameFile(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> oldPath, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> newPath)
        {
            return (FsResult)_fileSystem.Get.RenameFile(in oldPath[0], in newPath[0]).Value;
        }

        [CmifCommand(6)]
        // RenameDirectory(buffer<bytes<0x301>, 0x19, 0x301> oldPath, buffer<bytes<0x301>, 0x19, 0x301> newPath)
        public FsResult RenameDirectory(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> oldPath, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> newPath)
        {
            return (FsResult)_fileSystem.Get.RenameDirectory(in oldPath[0], in newPath[0]).Value;
        }

        [CmifCommand(7)]
        // GetEntryType(buffer<bytes<0x301>, 0x19, 0x301> path) -> nn::fssrv::sf::DirectoryEntryType
        public FsResult GetEntryType(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path, 
            out uint entryType)
        {
            return (FsResult)_fileSystem.Get.GetEntryType(out entryType, in path[0]).Value;
        }

        [CmifCommand(8)]
        // OpenFile(u32 mode, buffer<bytes<0x301>, 0x19, 0x301> path) -> object<nn::fssrv::sf::IFile> file
        public FsResult OpenFile(
            uint mode, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path, 
            out IFile file)
        {
            file = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFile> lFile = new();

            FsResult result = (FsResult)_fileSystem.Get.OpenFile(ref lFile.Ref, in path[0], mode).Value;

            if (result == FsResult.Success)
            {
                file = new File(ref lFile.Ref);
            }

            return result;
        }

        [CmifCommand(9)]
        // OpenDirectory(u32 filter_flags, buffer<bytes<0x301>, 0x19, 0x301> path) -> object<nn::fssrv::sf::IDirectory> directory
        public FsResult OpenDirectory(
            uint flags, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path, 
            out IDirectory directory)
        {
            directory = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IDirectory> dir = new();

            FsResult result = (FsResult)_fileSystem.Get.OpenDirectory(ref dir.Ref, in path[0], flags).Value;

            if (result == FsResult.Success)
            {
                directory = new Directory(ref dir.Ref);
            }
            else
            {
                
            }

            return result;
        }

        [CmifCommand(10)]
        // Commit()
        public FsResult Commit()
        {
            FsResult resultCode = (FsResult)_fileSystem.Get.Commit().Value;
            if (resultCode == FsResult.PathAlreadyInUse)
            {
                Logger.Warning?.Print(LogClass.ServiceFs, "The file system is already in use by another process.");
            }

            return resultCode;
        }

        [CmifCommand(11)]
        // GetFreeSpaceSize(buffer<bytes<0x301>, 0x19, 0x301> path) -> u64 totalFreeSpace
        public FsResult GetFreeSpaceSize(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path, 
            out long freeSpace)
        {
            return (FsResult)_fileSystem.Get.GetFreeSpaceSize(out freeSpace, in path[0]).Value;
        }

        [CmifCommand(12)]
        // GetTotalSpaceSize(buffer<bytes<0x301>, 0x19, 0x301> path) -> u64 totalSize
        public FsResult GetTotalSpaceSize(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path, 
            out long totalSpace)
        {
            return (FsResult)_fileSystem.Get.GetTotalSpaceSize(out totalSpace, in path[0]).Value;
        }

        [CmifCommand(13)]
        // CleanDirectoryRecursively(buffer<bytes<0x301>, 0x19, 0x301> path)
        public FsResult CleanDirectoryRecursively([Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path)
        {
            return (FsResult)_fileSystem.Get.CleanDirectoryRecursively(in path[0]).Value;
        }

        [CmifCommand(14)]
        // GetFileTimeStampRaw(buffer<bytes<0x301>, 0x19, 0x301> path) -> bytes<0x20> timestamp
        public FsResult GetFileTimeStampRaw(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<Path> path, 
            out FileTimeStampRaw timestamp)
        {
            return (FsResult)_fileSystem.Get.GetFileTimeStampRaw(out timestamp, in path[0]).Value;
        }

        [CmifCommand(16)]
        public FsResult GetFileSystemAttribute(out FileSystemAttribute attribute)
        {
            return (FsResult)_fileSystem.Get.GetFileSystemAttribute(out attribute).Value;
        }

        public void Dispose()
        {
            _fileSystem.Destroy();
        }
    }
}
