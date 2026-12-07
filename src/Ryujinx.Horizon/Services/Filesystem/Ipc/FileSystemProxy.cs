using LibHac;
using LibHac.Common;
using LibHac.Fs;
using LibHac.Fs.Shim;
using LibHac.FsSystem;
using LibHac.Sf;
using LibHac.Tools.FsSystem;
using LibHac.Tools.FsSystem.NcaUtils;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Fssrv.Types;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Spl.Types;
using Ryujinx.Horizon.Services.Ncm;
using System;
using System.IO;
using FspPath = LibHac.FsSrv.Sf.FspPath;
using IStorage = Ryujinx.Horizon.Sdk.Fssrv.Sf.IStorage;
using SaveDataAttribute = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataAttribute;
using SaveDataCreationInfo = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataCreationInfo;
using SaveDataMetaInfo = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataMetaInfo;
using HashSalt = Ryujinx.Horizon.Sdk.Fssrv.Types.HashSalt;
using SaveDataFilter = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataFilter;
using RightsId = Ryujinx.Horizon.Sdk.Ncm.Types.RightsId;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class FileSystemProxy : IFileSystemProxy, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.IFileSystemProxy> _baseFileSystemProxy;
        private ulong _pid;

        public FileSystemProxy()
        {
            HorizonClient applicationClient = LibHacHorizonManager.ApplicationClient;
            _baseFileSystemProxy = applicationClient.Fs.Impl.GetFileSystemProxyServiceObject();
        }

        [CmifCommand(1)]
        // SetCurrentProcess(u64, pid)
        public FsResult SetCurrentProcess([ClientProcessId] ulong pid, ulong pidPlaceholder)
        {
            // Move ApplicationClient logic here
            _pid = pid;
            
            return FsResult.Success;
        }

        [CmifCommand(8)]
        // OpenFileSystemWithId(nn::fssrv::sf::FileSystemType filesystem_type, nn::ApplicationId tid, buffer<bytes<0x301>, 0x19, 0x301> path)
        // -> object<nn::fssrv::sf::IFileSystem> contentFs
        public FsResult OpenFileSystemWithId(
            FileSystemType fileSystemType,
            ulong titleId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<byte> path,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            string switchPath = StringUtils.ReadAsciiString(path, out _);
            string fullPath = VirtualFileSystem.SwitchPathToSystemPath(switchPath);

            if (!System.IO.File.Exists(fullPath))
            {
                if (fullPath!.Contains('.'))
                {
                    FsResult result = FileSystemProxyHelper.OpenFileSystemFromInternalFile(fullPath, out fileSystem);

                    return result;
                }

                return FsResult.PathNotFound;
            }

            FileStream fileStream = new(fullPath, FileMode.Open, FileAccess.Read);
            string extension = System.IO.Path.GetExtension(fullPath);

            if (extension == ".nca")
            {
                FsResult result = FileSystemProxyHelper.OpenNcaFs(fullPath, fileStream.AsStorage(), out fileSystem);

                return result;
            }
            else if (extension == ".nsp")
            {
                FsResult result = FileSystemProxyHelper.OpenNsp(fullPath, out fileSystem);

                return result;
            }

            return FsResult.InvalidInput;
        }

        [CmifCommand(11)]
        // OpenBisFileSystem(nn::fssrv::sf::Partition partitionID, buffer<bytes<0x301>, 0x19, 0x301>) -> object<nn::fssrv::sf::IFileSystem> Bis
        public FsResult OpenBisFileSystem(
            BisPartitionId bisPartitionId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<FspPath> path,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenBisFileSystem(ref fs.Ref, in path[0], bisPartitionId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(12)]
        // OpenBisStorage(u32 partitionId) -> object<nn::fssrv::sf::IStorage> bisStorage
        public FsResult OpenBisStorage(BisPartitionId bisPartitionId, out IStorage storage)
        {
            storage = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IStorage> strg = new();

            Result result = _baseFileSystemProxy.Get.OpenBisStorage(ref strg.Ref, bisPartitionId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            storage = new Storage(ref strg.Ref);

            return FsResult.Success;
        }

        [CmifCommand(13)]
        // InvalidateBisCache() -> ()
        public FsResult InvalidateBisCache()
        {
            return (FsResult)_baseFileSystemProxy.Get.InvalidateBisCache().Value;
        }

        [CmifCommand(18)]
        // OpenSdCardFileSystem() -> object<nn::fssrv::sf::IFileSystem>
        public FsResult OpenSdCardFileSystem(out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenSdCardFileSystem(ref fs.Ref);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(19)]
        // FormatSdCardFileSystem() -> ()
        public FsResult FormatSdCardFileSystem()
        {
            return (FsResult)_baseFileSystemProxy.Get.FormatSdCardFileSystem().Value;
        }

        [CmifCommand(21)]
        // DeleteSaveDataFileSystem(u64 saveDataId) -> ()
        public FsResult DeleteSaveDataFileSystem(ulong saveDataId)
        {
            return (FsResult)_baseFileSystemProxy.Get.DeleteSaveDataFileSystem(saveDataId).Value;
        }

        [CmifCommand(22)]
        // CreateSaveDataFileSystem(nn::fs::SaveDataAttribute attribute, nn::fs::SaveDataCreationInfo creationInfo, nn::fs::SaveDataMetaInfo metaInfo) -> ()
        public FsResult CreateSaveDataFileSystem(
            SaveDataAttribute attribute,
            SaveDataCreationInfo creationInfo,
            SaveDataMetaInfo metaInfo)
        {
            return (FsResult)_baseFileSystemProxy.Get.CreateSaveDataFileSystem(in attribute.LibHac, in creationInfo.LibHac, in metaInfo.LibHac).Value;
        }

        [CmifCommand(23)]
        // CreateSaveDataFileSystemBySystemSaveDataId(nn::fs::SaveDataAttribute attribute, nn::fs::SaveDataCreationInfo creationInfo) -> ()
        public FsResult CreateSaveDataFileSystemBySystemSaveDataId(
            SaveDataAttribute attribute,
            SaveDataCreationInfo creationInfo)
        {
            return (FsResult)_baseFileSystemProxy.Get.CreateSaveDataFileSystemBySystemSaveDataId(in attribute.LibHac, in creationInfo.LibHac).Value;
        }

        [CmifCommand(24)]
        // RegisterSaveDataFileSystemAtomicDeletion(buffer<u64, 5> saveDataIds) -> ()
        public FsResult RegisterSaveDataFileSystemAtomicDeletion(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> saveDataIds)
        {
            return (FsResult)_baseFileSystemProxy.Get.RegisterSaveDataFileSystemAtomicDeletion(new InBuffer(saveDataIds)).Value;
        }

        [CmifCommand(25)]
        // DeleteSaveDataFileSystemBySaveDataSpaceId(u8 spaceId, u64 saveDataId) -> ()
        public FsResult DeleteSaveDataFileSystemBySaveDataSpaceId(SaveDataSpaceId spaceId, ulong saveDataId)
        {
            return (FsResult)_baseFileSystemProxy.Get.DeleteSaveDataFileSystemBySaveDataSpaceId(spaceId, saveDataId).Value;
        }

        [CmifCommand(26)]
        // FormatSdCardDryRun() -> ()
        public FsResult FormatSdCardDryRun()
        {
            return (FsResult)_baseFileSystemProxy.Get.FormatSdCardDryRun().Value;
        }

        [CmifCommand(27)]
        // IsExFatSupported() -> (u8 isSupported)
        public FsResult IsExFatSupported(out bool isSupported)
        {
            return (FsResult)_baseFileSystemProxy.Get.IsExFatSupported(out isSupported).Value;
        }

        [CmifCommand(28)]
        // DeleteSaveDataFileSystemBySaveDataAttribute(u8 spaceId, nn::fs::SaveDataAttribute attribute) -> ()
        public FsResult DeleteSaveDataFileSystemBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute)
        {
            return (FsResult)_baseFileSystemProxy.Get.DeleteSaveDataFileSystemBySaveDataAttribute(spaceId, in attribute.LibHac).Value;
        }

        [CmifCommand(30)]
        // OpenGameCardStorage(u32 handle, u32 partitionId) -> object<nn::fssrv::sf::IStorage>
        public FsResult OpenGameCardStorage(
            uint handle, 
            GameCardPartitionRaw partitionId,
            out IStorage storage)
        {
            storage = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IStorage> strg = new();

            Result result = _baseFileSystemProxy.Get.OpenGameCardStorage(ref strg.Ref, handle, partitionId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            storage = new Storage(ref strg.Ref);

            return FsResult.Success;
        }

        [CmifCommand(31)]
        // OpenGameCardFileSystem(u32 handle, u32 partitionId) -> object<nn::fssrv::sf::IFileSystem>
        public FsResult OpenGameCardFileSystem(
            uint handle,
            GameCardPartition partitionId,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenGameCardFileSystem(ref fs.Ref, handle, partitionId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(32)]
        // ExtendSaveDataFileSystem(u8 spaceId, u64 saveDataId, s64 dataSize, s64 journalSize) -> ()
        public FsResult ExtendSaveDataFileSystem(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            long dataSize,
            long journalSize)
        {
            return (FsResult)_baseFileSystemProxy.Get.ExtendSaveDataFileSystem(spaceId, saveDataId, dataSize, journalSize).Value;
        }

        [CmifCommand(33)]
        // DeleteCacheStorage(u16 index) -> ()
        public FsResult DeleteCacheStorage(ushort index)
        {
            return (FsResult)_baseFileSystemProxy.Get.DeleteCacheStorage(index).Value;
        }

        [CmifCommand(34)]
        // GetCacheStorageSize(u16 index) -> (s64 dataSize, s64 journalSize)
        public FsResult GetCacheStorageSize(ushort index, out long dataSize, out long journalSize)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetCacheStorageSize(out dataSize, out journalSize, index).Value;
        }

        [CmifCommand(35)]
        // CreateSaveDataFileSystemWithHashSalt(nn::fs::SaveDataAttribute attribute, nn::fs::SaveDataCreationInfo creationInfo, nn::fs::SaveDataMetaInfo metaInfo nn::fs::HashSalt hashSalt) -> ()
        public FsResult CreateSaveDataFileSystemWithHashSalt(
            SaveDataAttribute attribute,
            SaveDataCreationInfo creationInfo,
            SaveDataMetaInfo metaCreateInfo,
            HashSalt hashSalt)
        {
            return (FsResult)_baseFileSystemProxy.Get.CreateSaveDataFileSystemWithHashSalt(in attribute.LibHac, in creationInfo.LibHac, in metaCreateInfo.LibHac, in hashSalt.LibHac).Value;
        }

        [CmifCommand(37)] // 14.0.0+
        // CreateSaveDataFileSystemWithCreationInfo2(buffer<nn::fs::SaveDataCreationInfo2, 25> creationInfo) -> ()
        public FsResult CreateSaveDataFileSystemWithCreationInfo2(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x200)] Span<SaveDataCreationInfo2> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.CreateSaveDataFileSystemWithCreationInfo2(in buffer[0]).Value;
        }

        [CmifCommand(51)]
        // OpenSaveDataFileSystem(u8 spaceId, nn::fs::SaveDataAttribute attribute) -> object<nn::fssrv::sf::IFileSystem> saveDataFs
        public FsResult OpenSaveDataFileSystem(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataFileSystem(ref fs.Ref, spaceId, in attribute.LibHac);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(52)]
        // OpenSaveDataFileSystemBySystemSaveDataId(u8 spaceId, nn::fs::SaveDataAttribute attribute) -> object<nn::fssrv::sf::IFileSystem> systemSaveDataFs
        public FsResult OpenSaveDataFileSystemBySystemSaveDataId(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataFileSystemBySystemSaveDataId(ref fs.Ref, spaceId, in attribute.LibHac);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(53)]
        // OpenReadOnlySaveDataFileSystem(u8 spaceId, nn::fs::SaveDataAttribute attribute) -> object<nn::fssrv::sf::IFileSystem>
        public FsResult OpenReadOnlySaveDataFileSystem(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenReadOnlySaveDataFileSystem(ref fs.Ref, spaceId, in attribute.LibHac);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(57)]
        // ReadSaveDataFileSystemExtraDataBySaveDataSpaceId(u8 spaceId, u64 saveDataId) -> (buffer<nn::fs::SaveDataExtraData, 6> extraData)
        public FsResult ReadSaveDataFileSystemExtraDataBySaveDataSpaceId(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.ReadSaveDataFileSystemExtraDataBySaveDataSpaceId(new OutBuffer(buffer), spaceId, saveDataId).Value;
        }

        [CmifCommand(58)]
        // ReadSaveDataFileSystemExtraData(u64 saveDataId) -> (buffer<nn::fs::SaveDataExtraData, 6> extraData)
        public FsResult ReadSaveDataFileSystemExtraData(
            ulong saveDataId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.ReadSaveDataFileSystemExtraData(new OutBuffer(buffer), saveDataId).Value;
        }

        [CmifCommand(59)]
        // WriteSaveDataFileSystemExtraData(u8 spaceId, u64 saveDataId, buffer<nn::fs::SaveDataExtraData, 5> extraData) -> ()
        public FsResult WriteSaveDataFileSystemExtraData(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.WriteSaveDataFileSystemExtraData(saveDataId, spaceId, new InBuffer(buffer)).Value;
        }

        [CmifCommand(60)]
        // OpenSaveDataInfoReader() -> object<nn::fssrv::sf::ISaveDataInfoReader>
        public FsResult OpenSaveDataInfoReader(out ISaveDataInfoReader reader)
        {
            reader = null;
            
            using SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader> infoReader = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataInfoReader(ref infoReader.Ref);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            reader = new SaveDataInfoReader(ref infoReader.Ref);

            return FsResult.Success;
        }

        [CmifCommand(61)]
        // OpenSaveDataInfoReaderBySaveDataSpaceId(u8 spaceId) -> object<nn::fssrv::sf::ISaveDataInfoReader>
        public FsResult OpenSaveDataInfoReaderBySaveDataSpaceId(
            SaveDataSpaceId spaceId, 
            out ISaveDataInfoReader reader)
        {
            reader = null;
            
            using SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader> infoReader = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataInfoReaderBySaveDataSpaceId(ref infoReader.Ref, spaceId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            reader = new SaveDataInfoReader(ref infoReader.Ref);

            return FsResult.Success;
        }

        [CmifCommand(62)]
        // OpenSaveDataInfoReaderOnlyCacheStorage() -> object<nn::fssrv::sf::ISaveDataInfoReader>
        public FsResult OpenSaveDataInfoReaderOnlyCacheStorage(out ISaveDataInfoReader reader)
        {
            reader = null;
            
            using SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader> infoReader = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataInfoReaderOnlyCacheStorage(ref infoReader.Ref);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            reader = new SaveDataInfoReader(ref infoReader.Ref);

            return FsResult.Success;
        }

        [CmifCommand(64)]
        // OpenSaveDataInternalStorageFileSystem(u8 spaceId, u64 saveDataId) -> object<nn::fssrv::sf::ISaveDataInfoReader>
        public FsResult OpenSaveDataInternalStorageFileSystem(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataInternalStorageFileSystem(ref fs.Ref, spaceId, saveDataId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(65)]
        // UpdateSaveDataMacForDebug(u8 spaceId, u64 saveDataId) -> ()
        public FsResult UpdateSaveDataMacForDebug(SaveDataSpaceId spaceId, ulong saveDataId)
        {
            return (FsResult)_baseFileSystemProxy.Get.UpdateSaveDataMacForDebug(spaceId, saveDataId).Value;
        }

        [CmifCommand(66)]
        public FsResult WriteSaveDataFileSystemExtraDataWithMask(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> mask)
        {
            return (FsResult)_baseFileSystemProxy.Get.WriteSaveDataFileSystemExtraDataWithMask(saveDataId, spaceId, new InBuffer(buffer), new InBuffer(mask)).Value;
        }

        [CmifCommand(67)]
        public FsResult FindSaveDataWithFilter(
            SaveDataSpaceId spaceId,
            SaveDataFilter filter,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer,
            out long count)
        {
            return (FsResult)_baseFileSystemProxy.Get.FindSaveDataWithFilter(out count, new OutBuffer(buffer), spaceId, in filter.LibHac).Value;
        }

        [CmifCommand(68)]
        public FsResult OpenSaveDataInfoReaderWithFilter(
            SaveDataSpaceId spaceId,
            SaveDataFilter filter,
            out ISaveDataInfoReader reader)
        {
            reader = null;
            
            using SharedRef<LibHac.FsSrv.Sf.ISaveDataInfoReader> infoReader = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataInfoReaderWithFilter(ref infoReader.Ref, spaceId, in filter.LibHac);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            reader = new SaveDataInfoReader(ref infoReader.Ref);

            return FsResult.Success;
        }

        [CmifCommand(69)]
        public FsResult ReadSaveDataFileSystemExtraDataBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.ReadSaveDataFileSystemExtraDataBySaveDataAttribute(new OutBuffer(buffer), spaceId, in attribute.LibHac).Value;
        }

        [CmifCommand(70)]
        public FsResult WriteSaveDataFileSystemExtraDataWithMaskBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> mask)
        {
            return (FsResult)_baseFileSystemProxy.Get.WriteSaveDataFileSystemExtraDataWithMaskBySaveDataAttribute(in attribute.LibHac, spaceId, new InBuffer(buffer), new InBuffer(mask)).Value;
        }

        [CmifCommand(71)]
        public FsResult ReadSaveDataFileSystemExtraDataWithMaskBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> mask,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.ReadSaveDataFileSystemExtraDataWithMaskBySaveDataAttribute(new OutBuffer(buffer), spaceId, in attribute.LibHac, new InBuffer(mask)).Value;
        }

        [CmifCommand(80)]
        public FsResult OpenSaveDataMetaFile(
            SaveDataSpaceId spaceId,
            uint metaType,
            SaveDataAttribute attribute,
            out IFile file)
        {
            file = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFile> f = new();

            Result result = _baseFileSystemProxy.Get.OpenSaveDataMetaFile(ref f.Ref, spaceId, in attribute.LibHac, (SaveDataMetaType)metaType);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            file = new File(ref f.Ref);

            return FsResult.Success;
        }

        [CmifCommand(84)]
        public FsResult ListAccessibleSaveDataOwnerId(
            int startIndex,
            int bufferCount,
            ProgramId programId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer,
            out int count)
        {
            return (FsResult)_baseFileSystemProxy.Get.ListAccessibleSaveDataOwnerId(out count, new OutBuffer(buffer), programId.LibHac, startIndex, bufferCount).Value;
        }

        [CmifCommand(100)]
        public FsResult OpenImageDirectoryFileSystem(
            ImageDirectoryId directoryId,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenImageDirectoryFileSystem(ref fs.Ref, directoryId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(101)]
        public FsResult OpenBaseFileSystem(
            BaseFileSystemId fileSystemId,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenBaseFileSystem(ref fs.Ref, fileSystemId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(110)]
        public FsResult OpenContentStorageFileSystem(
            ContentStorageId contentStorageId,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenContentStorageFileSystem(ref fs.Ref, contentStorageId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(120)]
        public FsResult OpenCloudBackupWorkStorageFileSystem(CloudBackupWorkStorageId storageId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceFs, new { storageId });
            throw new NotImplementedException(); // reimplementing behavior from LibHac 0.19.0
        }

        [CmifCommand(130)]
        public FsResult OpenCustomStorageFileSystem(
            CustomStorageId customStorageId,
            out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenCustomStorageFileSystem(ref fs.Ref, customStorageId);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(200)]
        // OpenDataStorageByCurrentProcess() -> object<nn::fssrv::sf::IStorage> dataStorage
        public FsResult OpenDataStorageByCurrentProcess(out IStorage storage)
        {
            LibHac.Fs.IStorage strg = Device.Current.FileSystem.GetRomFs(_pid).AsStorage(true);
            using SharedRef<LibHac.Fs.IStorage> sharedStorage = new(strg);
            using SharedRef<LibHac.FsSrv.Sf.IStorage> sfStorage = new(new LibHac.FsSrv.Impl.StorageInterfaceAdapter(ref sharedStorage.Ref));

            storage = new Storage(ref sfStorage.Ref);

            return FsResult.Success;
        }

        [CmifCommand(202)]
        // OpenDataStorageByDataId(u8 storageId, nn::ncm::DataId dataId) -> object<nn::fssrv::sf::IStorage> dataStorage
        public FsResult OpenDataStorageByDataId(
            StorageId storageId,
            ulong titleId,
            out IStorage storage)
        {
            storage = null;
            
            // We do a mitm here to find if the request is for an AOC.
            // This is because AOC can be distributed over multiple containers in the emulator.
            if (NcmService.ContentManager.GetAocDataStorage(titleId, out LibHac.Fs.IStorage aocStorage, Device.Current.Config.FsIntegrityCheckLevel))
            {
                Logger.Info?.Print(LogClass.Loader, $"Opened AddOnContent Data TitleID={titleId:X16}");

                LibHac.Fs.IStorage strg = Device.Current.FileSystem.ModLoader.ApplyRomFsMods(titleId, aocStorage);
                using SharedRef<LibHac.Fs.IStorage> sharedStorage = new(strg);
                using SharedRef<LibHac.FsSrv.Sf.IStorage> sfStorage = new(new LibHac.FsSrv.Impl.StorageInterfaceAdapter(ref sharedStorage.Ref));

                storage = new Storage(ref sfStorage.Ref);

                return FsResult.Success;
            }

            NcaContentType contentType = NcaContentType.Data;

            StorageId installedStorage = NcmService.ContentManager.GetInstalledStorage(titleId, contentType, storageId);

            if (installedStorage == StorageId.None)
            {
                contentType = NcaContentType.PublicData;

                installedStorage = NcmService.ContentManager.GetInstalledStorage(titleId, contentType, storageId);
            }

            if (installedStorage != StorageId.None)
            {
                string contentPath = NcmService.ContentManager.GetInstalledContentPath(titleId, storageId, contentType);
                string installPath = VirtualFileSystem.SwitchPathToSystemPath(contentPath);

                if (!string.IsNullOrWhiteSpace(installPath))
                {
                    string ncaPath = installPath;

                    if (System.IO.File.Exists(ncaPath))
                    {
                        try
                        {
                            LibHac.Fs.IStorage ncaStorage = new LocalStorage(ncaPath, FileAccess.Read, FileMode.Open);
                            Nca nca = new(Device.Current.FileSystem.KeySet, ncaStorage);
                            LibHac.Fs.IStorage romfsStorage = nca.OpenStorage(NcaSectionType.Data, Device.Current.Config.FsIntegrityCheckLevel);
                            using SharedRef<LibHac.Fs.IStorage> sharedStorage = new(romfsStorage);
                            using SharedRef<LibHac.FsSrv.Sf.IStorage> sfStorage = new(new LibHac.FsSrv.Impl.StorageInterfaceAdapter(ref sharedStorage.Ref));

                            storage = new Storage(ref sfStorage.Ref);
                        }
                        catch (HorizonResultException ex)
                        {
                            return (FsResult)ex.ResultValue.Value;
                        }

                        return FsResult.Success;
                    }
                    else
                    {
                        throw new FileNotFoundException($"No Nca found in Path `{ncaPath}`.");
                    }
                }
                else
                {
                    throw new DirectoryNotFoundException($"Path for title id {titleId:x16} on Storage {storageId} was not found in Path {installPath}.");
                }
            }

            throw new FileNotFoundException($"System archive with titleid {titleId:x16} was not found on Storage {storageId}. Found in {installedStorage}.");
        }

        [CmifCommand(203)]
        // OpenPatchDataStorageByCurrentProcess() -> object<nn::fssrv::sf::IStorage>
        public FsResult OpenPatchDataStorageByCurrentProcess(out IStorage storage)
        {
            LibHac.Fs.IStorage strg = Device.Current.FileSystem.GetRomFs(_pid).AsStorage(true);
            using SharedRef<LibHac.Fs.IStorage> sharedStorage = new(strg);
            using SharedRef<LibHac.FsSrv.Sf.IStorage> sfStorage = new(new LibHac.FsSrv.Impl.StorageInterfaceAdapter(ref sharedStorage.Ref));

            storage = new Storage(ref sfStorage.Ref);

            return FsResult.Success;
        }

        [CmifCommand(205)]
        // OpenDataStorageWithProgramIndex(u8 program_index) -> object<nn::fssrv::sf::IStorage>
        public FsResult OpenDataStorageWithProgramIndex(
            byte programIndex,
            out IStorage storage)
        {
            if ((Horizon.GetCurrentProcess().TitleId & 15L) != programIndex)
            {
                throw new NotImplementedException($"Accessing storage from other programs is not supported (program index = {programIndex}).");
            }

            LibHac.Fs.IStorage strg = Device.Current.FileSystem.GetRomFs(_pid).AsStorage(true);
            using SharedRef<LibHac.Fs.IStorage> sharedStorage = new(strg);
            using SharedRef<LibHac.FsSrv.Sf.IStorage> sfStorage = new(new LibHac.FsSrv.Impl.StorageInterfaceAdapter(ref sharedStorage.Ref));

            storage = new Storage(ref sfStorage.Ref);

            return FsResult.Success;
        }

        [CmifCommand(400)]
        // OpenDataStorageByCurrentProcess() -> object<nn::fssrv::sf::IDeviceOperator> deviceOperator
        public FsResult OpenDeviceOperator(out IDeviceOperator deviceOperator)
        {
            deviceOperator = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IDeviceOperator> devOp = new();

            Result result = _baseFileSystemProxy.Get.OpenDeviceOperator(ref devOp.Ref);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            deviceOperator = new DeviceOperator(ref devOp.Ref);

            return FsResult.Success;
        }

        [CmifCommand(601)]
        public FsResult QuerySaveDataTotalSize(
            long dataSize,
            long journalSize,
            out long totalSize)
        {
            return (FsResult)_baseFileSystemProxy.Get.QuerySaveDataTotalSize(out totalSize, dataSize, journalSize).Value;
        }

        [CmifCommand(511)]
        public FsResult NotifySystemDataUpdateEvent()
        {
            return (FsResult)_baseFileSystemProxy.Get.NotifySystemDataUpdateEvent().Value;
        }

        [CmifCommand(523)]
        public FsResult SimulateDeviceDetectionEvent(
            bool signalEvent,
            SdmmcPort port,
            SimulatingDeviceDetectionMode mode)
        {
            return (FsResult)_baseFileSystemProxy.Get.SimulateDeviceDetectionEvent(port, mode, signalEvent).Value;
        }

        [CmifCommand(602)]
        public FsResult VerifySaveDataFileSystem(
            ulong saveDataId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.VerifySaveDataFileSystem(saveDataId, new OutBuffer(buffer)).Value;
        }

        [CmifCommand(603)]
        public FsResult CorruptSaveDataFileSystem(ulong saveDataId)
        {
            return (FsResult)_baseFileSystemProxy.Get.CorruptSaveDataFileSystem(saveDataId).Value;
        }

        [CmifCommand(604)]
        public FsResult CreatePaddingFile(long size)
        {
            return (FsResult)_baseFileSystemProxy.Get.CreatePaddingFile(size).Value;
        }

        [CmifCommand(605)]
        public FsResult DeleteAllPaddingFiles()
        {
            return (FsResult)_baseFileSystemProxy.Get.DeleteAllPaddingFiles().Value;
        }

        [CmifCommand(606)]
        public FsResult GetRightsId(StorageId storageId, ProgramId programId, out RightsId rightsId)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetRightsId(out rightsId.LibHac, programId.LibHac, storageId.ToLibHac()).Value;
        }

        [CmifCommand(607)]
        public FsResult RegisterExternalKey(RightsId rightsId, AccessKey accessKey)
        {
            return (FsResult)_baseFileSystemProxy.Get.RegisterExternalKey(in rightsId.LibHac, in accessKey.LibHac).Value;
        }

        [CmifCommand(608)]
        public FsResult UnregisterAllExternalKey()
        {
            return (FsResult)_baseFileSystemProxy.Get.UnregisterAllExternalKey().Value;
        }

        [CmifCommand(609)]
        public FsResult GetRightsIdByPath(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<FspPath> path,
            out RightsId rightsId)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetRightsIdAndKeyGenerationByPath(out rightsId.LibHac, out _, in path[0], ContentAttributes.None).Value;
        }

        [CmifCommand(610)]
        public FsResult GetRightsIdAndKeyGenerationByPath(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<FspPath> path, 
            out byte keyGeneration,
            out RightsId rightsId)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetRightsIdAndKeyGenerationByPath(out rightsId.LibHac, out keyGeneration, in path[0], ContentAttributes.None).Value;
        }

        [CmifCommand(611)]
        public FsResult SetCurrentPosixTimeWithTimeDifference(int timeDifference, long time)
        {
            return (FsResult)_baseFileSystemProxy.Get.SetCurrentPosixTimeWithTimeDifference(time, timeDifference).Value;
        }

        [CmifCommand(612)]
        public FsResult GetFreeSpaceSizeForSaveData(SaveDataSpaceId spaceId, out long freeSpaceSize)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetFreeSpaceSizeForSaveData(out freeSpaceSize, spaceId).Value;
        }

        [CmifCommand(613)]
        public FsResult VerifySaveDataFileSystemBySaveDataSpaceId(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.VerifySaveDataFileSystemBySaveDataSpaceId(spaceId, saveDataId, new OutBuffer(buffer)).Value;
        }

        [CmifCommand(614)]
        public FsResult CorruptSaveDataFileSystemBySaveDataSpaceId(
            SaveDataSpaceId spaceId,
            ulong saveDataId)
        {
            return (FsResult)_baseFileSystemProxy.Get.CorruptSaveDataFileSystemBySaveDataSpaceId(spaceId, saveDataId).Value;
        }

        [CmifCommand(615)]
        public FsResult QuerySaveDataInternalStorageTotalSize(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            out long size)
        {
            return (FsResult)_baseFileSystemProxy.Get.QuerySaveDataInternalStorageTotalSize(out size, spaceId, saveDataId).Value;
        }

        [CmifCommand(616)]
        public FsResult GetSaveDataCommitId(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            out long commitId)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetSaveDataCommitId(out commitId, spaceId, saveDataId).Value;
        }

        [CmifCommand(617)]
        public FsResult UnregisterExternalKey(RightsId rightsId)
        {
            return (FsResult)_baseFileSystemProxy.Get.UnregisterExternalKey(in rightsId.LibHac).Value;
        }

        [CmifCommand(620)]
        public FsResult SetSdCardEncryptionSeed(EncryptionSeed encryptionSeed)
        {
            return (FsResult)_baseFileSystemProxy.Get.SetSdCardEncryptionSeed(in encryptionSeed).Value;
        }

        [CmifCommand(630)]
        // SetSdCardAccessibility(u8 isAccessible)
        public FsResult SetSdCardAccessibility(bool isAccessible)
        {
            return (FsResult)_baseFileSystemProxy.Get.SetSdCardAccessibility(isAccessible).Value;
        }

        [CmifCommand(631)]
        // IsSdCardAccessible() -> u8 isAccessible
        public FsResult IsSdCardAccessible(out bool isAccessible)
        {
            return (FsResult)_baseFileSystemProxy.Get.IsSdCardAccessible(out isAccessible).Value;
        }

        [CmifCommand(702)]
        public FsResult IsAccessFailureDetected(ulong processId, out bool isDetected)
        {
            return (FsResult)_baseFileSystemProxy.Get.IsAccessFailureDetected(out isDetected, processId).Value;
        }

        [CmifCommand(710)]
        public FsResult ResolveAccessFailure(ulong processId)
        {
            return (FsResult)_baseFileSystemProxy.Get.ResolveAccessFailure(processId).Value;
        }

        [CmifCommand(720)]
        public FsResult AbandonAccessFailure(ulong processId)
        {
            return (FsResult)_baseFileSystemProxy.Get.AbandonAccessFailure(processId).Value;
        }

        [CmifCommand(800)]
        public FsResult GetAndClearErrorInfo(out FileSystemProxyErrorInfo errorInfo)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetAndClearErrorInfo(out errorInfo).Value;
        }

        [CmifCommand(810)]
        public FsResult RegisterProgramIndexMapInfo(
            int programCount, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.RegisterProgramIndexMapInfo(new InBuffer(buffer), programCount).Value;
        }

        [CmifCommand(1000)]
        public FsResult SetBisRootForHost(
            BisPartitionId partitionId, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<FspPath> path)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceFs, new { partitionId, FspPath = path[0] });

            throw new NotImplementedException(); // reimplementing behavior from LibHac 0.19.0
        }

        [CmifCommand(1001)]
        public FsResult SetSaveDataSize(long dataSize, long journalSize)
        {
            return (FsResult)_baseFileSystemProxy.Get.SetSaveDataSize(dataSize, journalSize).Value;
        }

        [CmifCommand(1002)]
        public FsResult SetSaveDataRootPath([Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x301)] Span<FspPath> path)
        {
            return (FsResult)_baseFileSystemProxy.Get.SetSaveDataRootPath(in path[0]).Value;
        }

        [CmifCommand(1003)]
        public FsResult DisableAutoSaveDataCreation()
        {
            return (FsResult)_baseFileSystemProxy.Get.DisableAutoSaveDataCreation().Value;
        }

        [CmifCommand(1004)]
        // SetGlobalAccessLogMode(u32 mode)
        public FsResult SetGlobalAccessLogMode(int mode)
        {
            Device.Current.System.GlobalAccessLogMode = mode;

            return FsResult.Success;
        }

        [CmifCommand(1005)]
        // GetGlobalAccessLogMode() -> u32 logMode
        public FsResult GetGlobalAccessLogMode(out int mode)
        {
            mode = Device.Current.System.GlobalAccessLogMode;

            return FsResult.Success;
        }

        [CmifCommand(1006)]
        // OutputAccessLogToSdCard(buffer<bytes, 5> log_text)
        public FsResult OutputAccessLogToSdCard([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            string message = StringUtils.ReadAsciiString(buffer, out _);

            // FS ends each line with a newline. Remove it because Ryujinx logging adds its own newline
            Logger.AccessLog?.PrintMsg(LogClass.ServiceFs, message.TrimEnd('\n'));

            return FsResult.Success;
        }

        [CmifCommand(1007)]
        public FsResult RegisterUpdatePartition()
        {
            return (FsResult)_baseFileSystemProxy.Get.RegisterUpdatePartition().Value;
        }

        [CmifCommand(1008)]
        public FsResult OpenRegisteredUpdatePartition(out IFileSystem fileSystem)
        {
            fileSystem = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = new();

            Result result = _baseFileSystemProxy.Get.OpenRegisteredUpdatePartition(ref fs.Ref);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            fileSystem = new FileSystem(ref fs.Ref);

            return FsResult.Success;
        }

        [CmifCommand(1009)]
        public FsResult GetAndClearMemoryReportInfo(out MemoryReportInfo reportInfo)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetAndClearMemoryReportInfo(out reportInfo).Value;
        }

        [CmifCommand(1011)]
        public FsResult GetProgramIndexForAccessLog(out int programIndex, out int programCount)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetProgramIndexForAccessLog(out programIndex, out programCount).Value;
        }

        [CmifCommand(1012)]
        public FsResult GetFsStackUsage(FsStackUsageThreadType threadType, out uint usage)
        {
            return (FsResult)_baseFileSystemProxy.Get.GetFsStackUsage(out usage, threadType).Value;
        }

        [CmifCommand(1013)]
        public FsResult UnsetSaveDataRootPath()
        {
            return (FsResult)_baseFileSystemProxy.Get.UnsetSaveDataRootPath().Value;
        }

        [CmifCommand(1014)]
        public FsResult OutputMultiProgramTagAccessLog()
        {
            return (FsResult)_baseFileSystemProxy.Get.OutputMultiProgramTagAccessLog().Value;
        }

        [CmifCommand(1016)]
        public FsResult FlushAccessLogOnSdCard()
        {
            // Logging the access log to the SD card isn't implemented, meaning this function will be a no-op since
            // there's nothing to flush. Return success until it's implemented.
            // return (ResultCode)_baseFileSystemProxy.Get.FlushAccessLogOnSdCard().Value;
            return FsResult.Success;
        }

        [CmifCommand(1017)]
        public FsResult OutputApplicationInfoAccessLog(ApplicationInfo info)
        {
            return (FsResult)_baseFileSystemProxy.Get.OutputApplicationInfoAccessLog(in info).Value;
        }

        [CmifCommand(1100)]
        public FsResult OverrideSaveDataTransferTokenSignVerificationKey([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            return (FsResult)_baseFileSystemProxy.Get.OverrideSaveDataTransferTokenSignVerificationKey(new InBuffer(buffer)).Value;
        }

        [CmifCommand(1110)]
        public FsResult CorruptSaveDataFileSystemByOffset(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            long offset)
        {
            return (FsResult)_baseFileSystemProxy.Get.CorruptSaveDataFileSystemByOffset(spaceId, saveDataId, offset).Value;
        }

        [CmifCommand(1200)] // 6.0.0+
        // OpenMultiCommitManager() -> object<nn::fssrv::sf::IMultiCommitManager>
        public FsResult OpenMultiCommitManager(out IMultiCommitManager multiCommitManager)
        {
            multiCommitManager = null;
            
            using SharedRef<LibHac.FsSrv.Sf.IMultiCommitManager> commitManager = new();

            Result result = _baseFileSystemProxy.Get.OpenMultiCommitManager(ref commitManager.Ref);
            if (result.IsFailure())
            {
                return (FsResult)result.Value;
            }

            multiCommitManager = new MultiCommitManager(ref commitManager.Ref);

            return FsResult.Success;
        }

        public void Dispose()
        {
            _baseFileSystemProxy.Destroy();
        }
    }
}
