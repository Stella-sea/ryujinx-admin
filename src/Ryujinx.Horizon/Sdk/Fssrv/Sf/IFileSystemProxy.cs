using LibHac.Fs;
using LibHac.FsSrv.Sf;
using Ryujinx.Horizon.Sdk.Fssrv.Types;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Spl.Types;
using System;
using SaveDataAttribute = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataAttribute;
using SaveDataCreationInfo = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataCreationInfo;
using SaveDataMetaInfo = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataMetaInfo;
using HashSalt = Ryujinx.Horizon.Sdk.Fssrv.Types.HashSalt;
using ProgramId = Ryujinx.Horizon.Sdk.Ncm.Types.ProgramId;
using SaveDataFilter = Ryujinx.Horizon.Sdk.Fssrv.Types.SaveDataFilter;
using RightsId = Ryujinx.Horizon.Sdk.Ncm.Types.RightsId;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    interface IFileSystemProxy : IServiceObject
    {
        public FsResult SetCurrentProcess(ulong pid, ulong pidPlaceholder);
        public FsResult OpenFileSystemWithId(
            FileSystemType fileSystemType,
            ulong titleId,
            Span<byte> path,
            out IFileSystem fileSystem);

        public FsResult OpenBisFileSystem(
            BisPartitionId bisPartitionId,
            Span<FspPath> path,
            out IFileSystem fileSystem);
        
        public FsResult OpenBisStorage(BisPartitionId bisPartitionId, out IStorage storage);
        public FsResult InvalidateBisCache();
        public FsResult OpenSdCardFileSystem(out IFileSystem fileSystem);
        public FsResult FormatSdCardFileSystem();
        public FsResult DeleteSaveDataFileSystem(ulong saveDataId);
        public FsResult CreateSaveDataFileSystem(
            SaveDataAttribute attribute,
            SaveDataCreationInfo creationInfo,
            SaveDataMetaInfo metaInfo);

        public FsResult CreateSaveDataFileSystemBySystemSaveDataId(
            SaveDataAttribute attribute,
            SaveDataCreationInfo creationInfo);
        
        public FsResult RegisterSaveDataFileSystemAtomicDeletion(Span<byte> saveDataIds);
        public FsResult DeleteSaveDataFileSystemBySaveDataSpaceId(SaveDataSpaceId spaceId, ulong saveDataId);
        public FsResult FormatSdCardDryRun();
        public FsResult IsExFatSupported(out bool isSupported);
        public FsResult DeleteSaveDataFileSystemBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute);

        public FsResult OpenGameCardStorage(
            uint handle, 
            GameCardPartitionRaw partitionId,
            out IStorage storage);

        public FsResult OpenGameCardFileSystem(
            uint handle,
            GameCardPartition partitionId,
            out IFileSystem fileSystem);

        public FsResult ExtendSaveDataFileSystem(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            long dataSize,
            long journalSize);

        public FsResult DeleteCacheStorage(ushort index);
        public FsResult GetCacheStorageSize(ushort index, out long dataSize, out long journalSize);
        public FsResult CreateSaveDataFileSystemWithHashSalt(
            SaveDataAttribute attribute,
            SaveDataCreationInfo creationInfo,
            SaveDataMetaInfo metaCreateInfo,
            HashSalt hashSalt);

        public FsResult CreateSaveDataFileSystemWithCreationInfo2(Span<SaveDataCreationInfo2> buffer);
        public FsResult OpenSaveDataFileSystem(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            out IFileSystem fileSystem);

        public FsResult OpenSaveDataFileSystemBySystemSaveDataId(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            out IFileSystem fileSystem);

        public FsResult OpenReadOnlySaveDataFileSystem(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            out IFileSystem fileSystem);

        public FsResult ReadSaveDataFileSystemExtraDataBySaveDataSpaceId(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            Span<byte> buffer);

        public FsResult ReadSaveDataFileSystemExtraData(
            ulong saveDataId,
            Span<byte> buffer);

        public FsResult WriteSaveDataFileSystemExtraData(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            Span<byte> buffer);
        
        public FsResult OpenSaveDataInfoReader(out ISaveDataInfoReader reader);
        public FsResult OpenSaveDataInfoReaderBySaveDataSpaceId(
            SaveDataSpaceId spaceId, 
            out ISaveDataInfoReader reader);

        public FsResult OpenSaveDataInfoReaderOnlyCacheStorage(out ISaveDataInfoReader reader);
        public FsResult OpenSaveDataInternalStorageFileSystem(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            out IFileSystem reader);
        
        public FsResult UpdateSaveDataMacForDebug(SaveDataSpaceId spaceId, ulong saveDataId);
        public FsResult WriteSaveDataFileSystemExtraDataWithMask(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            Span<byte> buffer,
            Span<byte> mask);

        public FsResult FindSaveDataWithFilter(
            SaveDataSpaceId spaceId,
            SaveDataFilter filter,
            Span<byte> buffer,
            out long count);

        public FsResult OpenSaveDataInfoReaderWithFilter(
            SaveDataSpaceId spaceId,
            SaveDataFilter filter,
            out ISaveDataInfoReader reader);

        public FsResult ReadSaveDataFileSystemExtraDataBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            Span<byte> buffer);

        public FsResult WriteSaveDataFileSystemExtraDataWithMaskBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            Span<byte> buffer,
            Span<byte> mask);

        public FsResult ReadSaveDataFileSystemExtraDataWithMaskBySaveDataAttribute(
            SaveDataSpaceId spaceId,
            SaveDataAttribute attribute,
            Span<byte> mask,
            Span<byte> buffer);

        public FsResult OpenSaveDataMetaFile(
            SaveDataSpaceId spaceId,
            uint metaType,
            SaveDataAttribute attribute,
            out IFile file);

        public FsResult ListAccessibleSaveDataOwnerId(
            int startIndex,
            int bufferCount,
            ProgramId programId,
            Span<byte> buffer,
            out int count);

        public FsResult OpenImageDirectoryFileSystem(
            ImageDirectoryId directoryId,
            out IFileSystem fileSystem);

        public FsResult OpenBaseFileSystem(
            BaseFileSystemId fileSystemId,
            out IFileSystem fileSystem);

        public FsResult OpenContentStorageFileSystem(
            ContentStorageId contentStorageId,
            out IFileSystem fileSystem);

        public FsResult OpenCloudBackupWorkStorageFileSystem(CloudBackupWorkStorageId storageId);

        public FsResult OpenCustomStorageFileSystem(
            CustomStorageId customStorageId,
            out IFileSystem fileSystem);

        public FsResult OpenDataStorageByCurrentProcess(out IStorage storage);
        public FsResult OpenDataStorageByDataId(
            StorageId storageId,
            ulong titleId,
            out IStorage storage);

        public FsResult OpenPatchDataStorageByCurrentProcess(out IStorage storage);
        public FsResult OpenDataStorageWithProgramIndex(
            byte programIndex,
            out IStorage storage);

        public FsResult OpenDeviceOperator(out IDeviceOperator deviceOperator);
        public FsResult QuerySaveDataTotalSize(
            long dataSize,
            long journalSize,
            out long totalSize);
        
        public FsResult NotifySystemDataUpdateEvent();
        public FsResult SimulateDeviceDetectionEvent(
            bool signalEvent,
            SdmmcPort port,
            SimulatingDeviceDetectionMode mode);

        public FsResult VerifySaveDataFileSystem(
            ulong saveDataId,
            Span<byte> buffer);
        
        public FsResult CorruptSaveDataFileSystem(ulong saveDataId);
        public FsResult CreatePaddingFile(long size);
        public FsResult DeleteAllPaddingFiles();
        public FsResult GetRightsId(StorageId storageId, ProgramId programId, out RightsId rightsId);
        public FsResult RegisterExternalKey(RightsId rightsId, AccessKey accessKey);
        public FsResult UnregisterAllExternalKey();
        public FsResult GetRightsIdByPath(Span<FspPath> path, out RightsId rightsId);
        public FsResult GetRightsIdAndKeyGenerationByPath(
            Span<FspPath> path, 
            out byte keyGeneration,
            out RightsId rightsId);

        public FsResult SetCurrentPosixTimeWithTimeDifference(int timeDifference, long time);
        public FsResult GetFreeSpaceSizeForSaveData(SaveDataSpaceId spaceId, out long freeSpaceSize);
        public FsResult VerifySaveDataFileSystemBySaveDataSpaceId(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            Span<byte> buffer);

        public FsResult CorruptSaveDataFileSystemBySaveDataSpaceId(
            SaveDataSpaceId spaceId,
            ulong saveDataId);

        public FsResult QuerySaveDataInternalStorageTotalSize(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            out long size);

        public FsResult GetSaveDataCommitId(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            out long commitId);
        
        public FsResult UnregisterExternalKey(RightsId rightsId);
        public FsResult SetSdCardEncryptionSeed(EncryptionSeed encryptionSeed);
        public FsResult SetSdCardAccessibility(bool isAccessible);
        public FsResult IsSdCardAccessible(out bool isAccessible);
        public FsResult IsAccessFailureDetected(ulong processId, out bool isDetected);
        public FsResult ResolveAccessFailure(ulong processId);
        public FsResult AbandonAccessFailure(ulong processId);
        public FsResult GetAndClearErrorInfo(out FileSystemProxyErrorInfo errorInfo);
        public FsResult RegisterProgramIndexMapInfo(int programCount, Span<byte> buffer);
        public FsResult SetBisRootForHost(BisPartitionId partitionId, Span<FspPath> path);
        public FsResult SetSaveDataSize(long dataSize, long journalSize);
        public FsResult SetSaveDataRootPath(Span<FspPath> path);
        public FsResult DisableAutoSaveDataCreation();
        public FsResult SetGlobalAccessLogMode(int mode);
        public FsResult GetGlobalAccessLogMode(out int mode);
        public FsResult OutputAccessLogToSdCard(Span<byte> buffer);
        public FsResult RegisterUpdatePartition();
        public FsResult OpenRegisteredUpdatePartition(out IFileSystem fileSystem);
        public FsResult GetAndClearMemoryReportInfo(out MemoryReportInfo reportInfo);
        public FsResult GetProgramIndexForAccessLog(out int programIndex, out int programCount);
        public FsResult GetFsStackUsage(FsStackUsageThreadType threadType, out uint usage);
        public FsResult UnsetSaveDataRootPath();
        public FsResult OutputMultiProgramTagAccessLog();
        public FsResult FlushAccessLogOnSdCard();
        public FsResult OutputApplicationInfoAccessLog(ApplicationInfo info);
        public FsResult OverrideSaveDataTransferTokenSignVerificationKey(Span<byte> buffer);
        public FsResult CorruptSaveDataFileSystemByOffset(
            SaveDataSpaceId spaceId,
            ulong saveDataId,
            long offset);

        public FsResult OpenMultiCommitManager(out IMultiCommitManager multiCommitManager);
    }
}
