using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Pdm.Types;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;
using Uid = Ryujinx.Horizon.Sdk.Account.Types.Uid;
using Result = Ryujinx.Horizon.Results.Result;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IApplicationFunctions : IServiceObject
    {
        public AmResult PopLaunchParameter(LaunchParameterKind kind, out IStorage storage);
        public AmResult CreateApplicationAndRequestToStart(ulong titleId);
        public AmResult EnsureSaveData(Uid userId, out long requiredSize);
        public AmResult GetDesiredLanguage(out LanguageCode desiredLanguageCode);
        public AmResult SetTerminateResult(Result result);
        public AmResult GetDisplayVersion(out Array16<byte> displayVersion);
        public AmResult ExtendSaveData(
            LibHac.Fs.SaveDataType saveDataType,
            Uid userId,
            long saveSize,
            long journalSize,
            out ulong resultCode);
        
        public AmResult GetSaveDataSize(
            LibHac.Fs.SaveDataType saveDataType,
            Uid userId,
            out long saveSize,
            out long journalSize);

        public AmResult CreateCacheStorage(
            ushort index,
            long saveSize,
            long journalSize,
            out LibHac.Fs.CacheStorageTargetMedia storageTarget,
            out long requiredSize);
        
        public AmResult GetSaveDataSizeMax(out long saveSizeMax, out long journalSizeMax);
        public AmResult GetCacheStorageMax(out int indexMax, out long dataAndJournalSizeMax);
        public AmResult BeginBlockingHomeButtonShortAndLongPressed(ulong unknown);
        public AmResult EndBlockingHomeButtonShortAndLongPressed();
        public AmResult BeginBlockingHomeButton(ulong nanoSeconds);
        public AmResult EndBlockingHomeButton();
        public AmResult NotifyRunning(out bool running);
        public AmResult GetPseudoDeviceId(out Uid pseudoDeviceId);
        public AmResult SetMediaPlaybackStateForApplication(bool enabled);
        public AmResult IsGamePlayRecordingSupported(out bool isSupported);
        public AmResult InitializeGamePlayRecording(ulong transferMemorySize, int transferMemoryHandle);
        public AmResult SetGamePlayRecordingState(uint state);
        public AmResult EnableApplicationCrashReport(bool applicationCrashReportEnabled);
        public AmResult InitializeApplicationCopyrightFrameBuffer(
            int width,
            int height,
            int transferMemoryHandle,
            ulong transferMemorySize);

        public AmResult SetApplicationCopyrightImage(
            int x,
            int y,
            int width,
            int height,
            uint windowOriginMode,
            Span<byte> frameBuffer);

        public AmResult SetApplicationCopyrightVisibility(bool visible);
        public AmResult QueryApplicationPlayStatistics(
            Span<ulong> titleIds, 
            out int count,
            Span<ApplicationPlayStatistics> statistics);

        public AmResult QueryApplicationPlayStatisticsByUid(
            Uid userId,
            Span<ulong> titleIds,
            out int count,
            Span<ApplicationPlayStatistics> statistics);
        
        public AmResult ExecuteProgram(ProgramSpecifyKind kind, ulong value);
        public AmResult ClearUserChannel();
        public AmResult UnpopToUserChannel(IStorage storage);
        public AmResult GetPreviousProgramIndex(out int previousProgramIndex);
        public AmResult GetGpuErrorDetectedSystemEvent(out int eventHandle);
        public AmResult GetFriendInvitationStorageChannelEvent(out int eventHandle);
        public AmResult TryPopFromFriendInvitationStorageChannel(out IStorage storage);
        public AmResult GetNotificationStorageChannelEvent(out int eventHandle);
        public AmResult GetHealthWarningDisappearedSystemEvent(out int eventHandle);
        public AmResult GetUnknownEvent(out int eventHandle);
        public AmResult PrepareForJit();
    }
}
