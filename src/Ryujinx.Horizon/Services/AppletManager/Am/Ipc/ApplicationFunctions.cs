using Ryujinx.Common.Logging;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Exceptions;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Pdm;
using Ryujinx.Horizon.Sdk.Pdm.Types;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Account;
using Ryujinx.Horizon.Services.Ncm;
using System;
using System.Numerics;
using System.Threading;
using Uid = Ryujinx.Horizon.Sdk.Account.Types.Uid;
using Result = Ryujinx.Horizon.Results.Result;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class ApplicationFunctions : IApplicationFunctions
    {
        private long _defaultSaveDataSize = 200000000;
        private long _defaultJournalSaveDataSize = 200000000;

        private readonly KEvent _gpuErrorDetectedSystemEvent;
        private readonly KEvent _friendInvitationStorageChannelEvent;
        private readonly KEvent _notificationStorageChannelEvent;
        private readonly KEvent _healthWarningDisappearedSystemEvent;
        private readonly KEvent _unknownEvent;

        private int _gpuErrorDetectedSystemEventHandle;
        private int _friendInvitationStorageChannelEventHandle;
        private int _notificationStorageChannelEventHandle;
        private int _healthWarningDisappearedSystemEventHandle;
        private int _unknownEventHandle;

        private bool _gamePlayRecordingState;

        private int _jitLoaded;
        
        private readonly ulong _pid;

        public ApplicationFunctions(ulong pid)
        {
            // TODO: Find where they are signaled.
            _gpuErrorDetectedSystemEvent = new KEvent();
            _friendInvitationStorageChannelEvent = new KEvent();
            _notificationStorageChannelEvent = new KEvent();
            _healthWarningDisappearedSystemEvent = new KEvent();
            _unknownEvent = new KEvent();
            
            _pid = pid;
        }

        [CmifCommand(1)]
        // PopLaunchParameter(LaunchParameterKind kind) -> object<nn::am::service::IStorage>
        public AmResult PopLaunchParameter(LaunchParameterKind kind, out IStorage storage)
        {
            storage = null;
            
            byte[] storageData;

            switch (kind)
            {
                case LaunchParameterKind.UserChannel:
                    storageData = AmService.UserChannelPersistence.Pop();
                    break;
                case LaunchParameterKind.PreselectedUser:
                    // Only the first 0x18 bytes of the Data seems to be actually used.
                    storageData = StorageHelper.MakeLaunchParams(AccountService.AccountManager.LastOpenedUser);
                    break;
                case LaunchParameterKind.Unknown:
                    throw new NotImplementedException("Unknown LaunchParameterKind.");
                default:
                    return AmResult.ObjectInvalid;
            }

            if (storageData == null)
            {
                return AmResult.NotAvailable;
            }

            storage = new Storage(storageData);

            return AmResult.Success;
        }

        [CmifCommand(12)] // 4.0.0+
        // CreateApplicationAndRequestToStart(u64 title_id)
        public AmResult CreateApplicationAndRequestToStart(ulong titleId)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { titleId });

            if (titleId == 0)
            {
                Device.Current.UIHandler.ExecuteProgram(ProgramSpecifyKind.RestartProgram, titleId);
            }
            else
            {
                throw new NotImplementedException();
            }

            return AmResult.Success;
        }

        [CmifCommand(20)]
        // EnsureSaveData(nn::account::Uid) -> u64
        public AmResult EnsureSaveData(Uid userId, out long requiredSize)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty nacp, applicationInstanceId);
            
            // Mask out the low nibble of the program ID to get the application ID
            LibHac.Ncm.ApplicationId applicationId = new(Device.Current.System.GetProcessByPid(_pid).TitleId);
            LibHac.Ns.ApplicationControlProperty libHacNacp = nacp;
            LibHac.Account.Uid uid = new(userId.High, userId.Low);

            return (AmResult)LibHac.Fs.ApplicationSaveDataManagement.EnsureApplicationSaveData(AmService.AmClient.Fs, out requiredSize, applicationId, in libHacNacp, in uid).Value;
        }

        [CmifCommand(21)]
        // GetDesiredLanguage() -> nn::settings::LanguageCode
        public AmResult GetDesiredLanguage(out LanguageCode desiredLanguageCode)
        {
            // This seems to be calling ns:am GetApplicationDesiredLanguage followed by ConvertApplicationLanguageToLanguageCode
            // Calls are from a IReadOnlyApplicationControlDataInterface object
            // ConvertApplicationLanguageToLanguageCode compares language code strings and returns the index
            // TODO: When above calls are implemented, switch to using ns:am

            desiredLanguageCode = default;
            
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty nacp, applicationInstanceId);
            int firstSupported = BitOperations.TrailingZeroCount(nacp.SupportedLanguageFlag);

            if (firstSupported > (int)TitleLanguage.Thai)
            {
                Logger.Warning?.Print(LogClass.ServiceAm, "Application has zero supported languages");

                return AmResult.Success;
            }
            
            desiredLanguageCode = Device.Current.System.State.DesiredLanguageCode;

            // If desired language is not supported by application, use first supported language from TitleLanguage.
            // TODO: In the future, a GUI could enable user-specified search priority
            if (((1 << (int)Device.Current.System.State.DesiredTitleLanguage) & nacp.SupportedLanguageFlag) == 0)
            {
                Language newLanguage = Enum.Parse<Language>(Enum.GetName(typeof(TitleLanguage), firstSupported)!);
                desiredLanguageCode = SystemStateMgr.GetLanguageCode((int)newLanguage);

                Logger.Info?.Print(LogClass.ServiceAm, $"Application doesn't support configured language. Using {newLanguage}");
            }

            return AmResult.Success;
        }

        [CmifCommand(22)]
        // SetTerminateResult(u32)
        public AmResult SetTerminateResult(Result result)
        {
            Logger.Info?.Print(LogClass.ServiceAm, $"Result = 0x{(uint)result:x8} ({result.ToPrintableResult()}).");

            return AmResult.Success;
        }

        [CmifCommand(23)]
        // GetDisplayVersion() -> nn::oe::DisplayVersion
        public AmResult GetDisplayVersion(out Array16<byte> displayVersion)
        {
            // If an NACP isn't found, the buffer will be all '\0' which seems to be the correct implementation.
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty nacp, applicationInstanceId);
            
            displayVersion = nacp.DisplayVersion;

            return AmResult.Success;
        }

        [CmifCommand(25)] // 3.0.0+
        // ExtendSaveData(u8 save_data_type, nn::account::Uid, s64 save_size, s64 journal_size) -> u64 result_code
        public AmResult ExtendSaveData(
            LibHac.Fs.SaveDataType saveDataType,
            Uid userId,
            long saveSize,
            long journalSize,
            out ulong resultCode)
        {
            // NOTE: Service calls nn::fs::ExtendApplicationSaveData.
            //       Since LibHac currently doesn't support this method, we can stub it for now.

            _defaultSaveDataSize = saveSize;
            _defaultJournalSaveDataSize = journalSize;

            resultCode = (uint)AmResult.Success;

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { saveDataType, userId, saveSize, journalSize });

            return AmResult.Success;
        }

        [CmifCommand(26)] // 3.0.0+
        // GetSaveDataSize(u8 save_data_type, nn::account::Uid) -> (s64 save_size, s64 journal_size)
        public AmResult GetSaveDataSize(
            LibHac.Fs.SaveDataType saveDataType,
            Uid userId,
            out long saveSize,
            out long journalSize)
        {
            // NOTE: Service calls nn::fs::FindSaveDataWithFilter with SaveDataType = 1 hardcoded.
            //       Then it calls nn::fs::GetSaveDataAvailableSize and nn::fs::GetSaveDataJournalSize to get the sizes.
            //       Since LibHac currently doesn't support the 2 last methods, we can hardcode the values to 200mb.

            saveSize = _defaultSaveDataSize;
            journalSize = _defaultJournalSaveDataSize;

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { saveDataType, userId });

            return AmResult.Success;
        }

        [CmifCommand(27)] // 5.0.0+
        // CreateCacheStorage(u16 index, s64 save_size, s64 journal_size) -> (u32 storageTarget, u64 requiredSize)
        public AmResult CreateCacheStorage(
            ushort index,
            long saveSize,
            long journalSize,
            out LibHac.Fs.CacheStorageTargetMedia storageTarget,
            out long requiredSize)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty nacp, applicationInstanceId);
            
            // Mask out the low nibble of the program ID to get the application ID
            LibHac.Ncm.ApplicationId applicationId = new(Device.Current.System.GetProcessByPid(_pid).TitleId);
            LibHac.Ns.ApplicationControlProperty libHacNacp = nacp;

            LibHac.Result result = LibHac.Fs.ApplicationSaveDataManagement.CreateApplicationCacheStorage(AmService.AmClient.Fs, 
                out requiredSize, out storageTarget, applicationId, in libHacNacp, index, saveSize, journalSize);

            if (result.IsFailure())
            {
                return (AmResult)result.Value;
            }

            return AmResult.Success;
        }

        [CmifCommand(28)] // 11.0.0+
        // GetSaveDataSizeMax() -> (s64 save_size_max, s64 journal_size_max)
        public AmResult GetSaveDataSizeMax(out long saveSizeMax, out long journalSizeMax)
        {
            // NOTE: We are currently using a stub for GetSaveDataSize() which returns the default values.
            //       For this method we shouldn't return anything lower than that, but since we aren't interacting
            //       with fs to get the actual sizes, we return the default values here as well.
            //       This also helps in case ExtendSaveData() has been executed and the default values were modified.

            saveSizeMax = _defaultSaveDataSize;
            journalSizeMax = _defaultJournalSaveDataSize;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(29)] // 11.0.0+
        // GetCacheStorageMax() -> (s32 index_max, s64 data_and_journal_size_max)
        public AmResult GetCacheStorageMax(out int indexMax, out long dataAndJournalSizeMax)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty nacp, applicationInstanceId);

            indexMax = nacp.CacheStorageIndexMax;
            dataAndJournalSizeMax = nacp.CacheStorageDataAndJournalSizeMax;

            return AmResult.Success;
        }

        [CmifCommand(30)]
        // BeginBlockingHomeButtonShortAndLongPressed()
        public AmResult BeginBlockingHomeButtonShortAndLongPressed(ulong unknown)
        {
            // NOTE: This set two internal fields at offsets 0x89 and 0x8B to value 1 then it signals an internal event.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(31)]
        // EndBlockingHomeButtonShortAndLongPressed()
        public AmResult EndBlockingHomeButtonShortAndLongPressed()
        {
            // NOTE: This set two internal fields at offsets 0x89 and 0x8B to value 0 then it signals an internal event.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(32)] // 2.0.0+
        // BeginBlockingHomeButton(u64 nano_second)
        public AmResult BeginBlockingHomeButton(ulong nanoSeconds)
        {
            // NOTE: This set two internal fields at offsets 0x89 to value 1 and 0x90 to value of "nanoSeconds" then it signals an internal event.

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { nanoSeconds });

            return AmResult.Success;
        }

        [CmifCommand(33)] // 2.0.0+
        // EndBlockingHomeButton()
        public AmResult EndBlockingHomeButton()
        {
            // NOTE: This set two internal fields at offsets 0x89 and 0x90 to value 0 then it signals an internal event.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(40)]
        // NotifyRunning() -> b8
        public AmResult NotifyRunning(out bool running)
        {
            running = true;

            return AmResult.Success;
        }

        [CmifCommand(50)] // 2.0.0+
        // GetPseudoDeviceId() -> nn::util::Uuid
        public AmResult GetPseudoDeviceId(out Uid pseudoDeviceId)
        {
            pseudoDeviceId = default;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(60)] // 2.0.0+
        // SetMediaPlaybackStateForApplication(bool enabled)
        public AmResult SetMediaPlaybackStateForApplication(bool enabled)
        {
            // NOTE: Service stores the "enabled" value in a private field, when enabled is false, it stores nn::os::GetSystemTick() too.

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { enabled });

            return AmResult.Success;
        }

        [CmifCommand(65)] // 3.0.0+
        // IsGamePlayRecordingSupported() -> u8
        public AmResult IsGamePlayRecordingSupported(out bool isSupported)
        {
            isSupported = _gamePlayRecordingState;

            return AmResult.Success;
        }

        [CmifCommand(66)] // 3.0.0+
        // InitializeGamePlayRecording(u64, handle<copy>)
        public AmResult InitializeGamePlayRecording(ulong transferMemorySize, [CopyHandle] int transferMemoryHandle)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(67)] // 3.0.0+
        // SetGamePlayRecordingState(u32)
        public AmResult SetGamePlayRecordingState(uint state)
        {
            _gamePlayRecordingState = state != 0;

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { _gamePlayRecordingState });

            return AmResult.Success;
        }

        [CmifCommand(90)] // 4.0.0+
        // EnableApplicationCrashReport(u8)
        public AmResult EnableApplicationCrashReport(bool applicationCrashReportEnabled)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { applicationCrashReportEnabled });

            return AmResult.Success;
        }

        [CmifCommand(100)] // 5.0.0+
        // InitializeApplicationCopyrightFrameBuffer(s32 width, s32 height, handle<copy, transfer_memory> transfer_memory, u64 transfer_memory_size)
        public AmResult InitializeApplicationCopyrightFrameBuffer(
            int width,
            int height,
            [CopyHandle] int transferMemoryHandle,
            ulong transferMemorySize)
        {
            ulong transferMemoryAddress =Horizon.GetCurrentProcess().HandleTable.GetObject<KTransferMemory>(transferMemoryHandle).Address;

            AmResult AmResult = AmResult.InvalidParameters;

            if (((transferMemorySize & 0x3FFFF) == 0) && width <= 1280 && height <= 720)
            {
                AmResult = InitializeApplicationCopyrightFrameBufferImpl(transferMemoryAddress, transferMemorySize, width, height);
            }

            if (transferMemoryHandle != 0)
            {
                Syscall.CloseHandle(transferMemoryHandle);
            }

            return AmResult;
        }

        private AmResult InitializeApplicationCopyrightFrameBufferImpl(ulong transferMemoryAddress, ulong transferMemorySize, int width, int height)
        {
            if ((transferMemorySize & 0x3FFFF) != 0)
            {
                return AmResult.InvalidParameters;
            }

            // if (_copyrightBuffer == null)
            {
                // TODO: Initialize buffer and object.

                Logger.Stub?.PrintStub(LogClass.ServiceAm, new { transferMemoryAddress, transferMemorySize, width, height });

                // return AmResult.Success;
            }

            return AmResult.Success;
        }

        [CmifCommand(101)] // 5.0.0+
        // SetApplicationCopyrightImage(buffer<bytes, 0x45> frame_buffer, s32 x, s32 y, s32 width, s32 height, s32 window_origin_mode)
        public AmResult SetApplicationCopyrightImage(
            int x,
            int y,
            int width,
            int height,
            uint windowOriginMode,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> frameBuffer)
        {
            AmResult resultCode = AmResult.InvalidParameters;

            if (((y | x) >= 0) && width >= 1 && height >= 1)
            {
                AmResult result = SetApplicationCopyrightImageImpl(x, y, width, height, frameBuffer, windowOriginMode);

                if (result != AmResult.Success)
                {
                    resultCode = result;
                }
                else
                {
                    resultCode = AmResult.Success;
                }
            }

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { frameBuffer.Length, x, y, width, height, windowOriginMode });

            return resultCode;
        }

        private AmResult SetApplicationCopyrightImageImpl(int x, int y, int width, int height, Span<byte> frameBuffer, uint windowOriginMode)
        {
            /*
            if (_copyrightBuffer == null)
            {
                return AmResult.NullCopyrightObject;
            }
            */

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { x, y, width, height, frameBuffer.Length, windowOriginMode });

            return AmResult.Success;
        }

        [CmifCommand(102)] // 5.0.0+
        // SetApplicationCopyrightVisibility(bool visible)
        public AmResult SetApplicationCopyrightVisibility(bool visible)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { visible });

            // NOTE: It sets an internal field and return AmResult.Success in all case.

            return AmResult.Success;
        }

        [CmifCommand(110)] // 5.0.0+
        // QueryApplicationPlayStatistics(buffer<bytes, 5> title_id_list) -> (buffer<bytes, 6> entries, s32 entries_count)
        public AmResult QueryApplicationPlayStatistics(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<ulong> titleIds, 
            out int count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ApplicationPlayStatistics> statistics)
        {
            // TODO: Call pdm:qry cmd 18 when IPC call between services will be implemented.

            return (AmResult)QueryPlayStatisticsManager.GetPlayStatistics(
                false,
                titleIds,
                out count,
                statistics);
        }

        [CmifCommand(111)] // 6.0.0+
        // QueryApplicationPlayStatisticsByUid(nn::account::Uid, buffer<bytes, 5> title_id_list) -> (buffer<bytes, 6> entries, s32 entries_count)
        public AmResult QueryApplicationPlayStatisticsByUid(
            Uid userId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<ulong> titleIds,
            out int count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ApplicationPlayStatistics> statistics)
        {
            // TODO: Call pdm:qry cmd 19 when IPC call between services will be implemented.
            
            return (AmResult)QueryPlayStatisticsManager.GetPlayStatistics(
                false,
                titleIds,
                out count,
                statistics,
                userId);
        }

        [CmifCommand(120)] // 5.0.0+
        // ExecuteProgram(ProgramSpecifyKind kind, u64 value)
        public AmResult ExecuteProgram(ProgramSpecifyKind kind, ulong value)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { kind, value });

            Device.Current.UIHandler.ExecuteProgram(kind, value);

            return AmResult.Success;
        }

        [CmifCommand(121)] // 5.0.0+
        // ClearUserChannel()
        public AmResult ClearUserChannel()
        {
            AmService.UserChannelPersistence.Clear();

            return AmResult.Success;
        }

        [CmifCommand(122)] // 5.0.0+
        // UnpopToUserChannel(object<nn::am::service::IStorage> input_storage)
        public AmResult UnpopToUserChannel(IStorage storage)
        {
            AmService.UserChannelPersistence.Push(storage.Data);

            return AmResult.Success;
        }

        [CmifCommand(123)] // 5.0.0+
        // GetPreviousProgramIndex() -> s32 program_index
        public AmResult GetPreviousProgramIndex(out int previousProgramIndex)
        {
            previousProgramIndex = AmService.UserChannelPersistence.PreviousIndex;

            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { previousProgramIndex });

            return AmResult.Success;
        }

        [CmifCommand(130)] // 8.0.0+
        // GetGpuErrorDetectedSystemEvent() -> handle<copy>
        public AmResult GetGpuErrorDetectedSystemEvent([CopyHandle] out int eventHandle)
        {
            if (_gpuErrorDetectedSystemEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_gpuErrorDetectedSystemEvent.ReadableEvent, out _gpuErrorDetectedSystemEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _gpuErrorDetectedSystemEventHandle;

            // NOTE: This is used by "sdk" NSO during applet-application initialization.
            //       A separate thread is setup where event-waiting is handled.
            //       When the Event is signaled, official sw will assert.

            return AmResult.Success;
        }

        [CmifCommand(140)] // 9.0.0+
        // GetFriendInvitationStorageChannelEvent() -> handle<copy>
        public AmResult GetFriendInvitationStorageChannelEvent([CopyHandle] out int eventHandle)
        {
            if (_friendInvitationStorageChannelEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_friendInvitationStorageChannelEvent.ReadableEvent, out _friendInvitationStorageChannelEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _friendInvitationStorageChannelEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(141)] // 9.0.0+
        // TryPopFromFriendInvitationStorageChannel() -> object<nn::am::service::IStorage>
        public AmResult TryPopFromFriendInvitationStorageChannel(out IStorage storage)
        {
            storage = null;
            
            // NOTE: IStorage are pushed in the channel with IApplicationAccessor PushToFriendInvitationStorageChannel
            //       If _friendInvitationStorageChannelEvent is signaled, the event is cleared.
            //       If an IStorage is available, returns it with AmResult.Success.
            //       If not, just returns AmResult.NotAvailable. Since we don't support friend feature for now, it's fine to do the same.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.NotAvailable;
        }

        [CmifCommand(150)] // 9.0.0+
        // GetNotificationStorageChannelEvent() -> handle<copy>
        public AmResult GetNotificationStorageChannelEvent([CopyHandle] out int eventHandle)
        {
            if (_notificationStorageChannelEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_notificationStorageChannelEvent.ReadableEvent, out _notificationStorageChannelEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _notificationStorageChannelEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(160)] // 9.0.0+
        // GetHealthWarningDisappearedSystemEvent() -> handle<copy>
        public AmResult GetHealthWarningDisappearedSystemEvent([CopyHandle] out int eventHandle)
        {
            if (_healthWarningDisappearedSystemEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_healthWarningDisappearedSystemEvent.ReadableEvent, out _healthWarningDisappearedSystemEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _healthWarningDisappearedSystemEventHandle;

            return AmResult.Success;
        }
        
        [CmifCommand(210)] // 20.0.0+
        // GetUnknownEvent() -> handle<copy>
        public AmResult GetUnknownEvent([CopyHandle] out int eventHandle)
        {
            if (_unknownEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_unknownEvent.ReadableEvent, out _unknownEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _unknownEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(1001)] // 10.0.0+
        // PrepareForJit()
        public AmResult PrepareForJit()
        {
            if (Interlocked.Exchange(ref _jitLoaded, 1) == 0)
            {
                string jitPath = NcmService.ContentManager.GetInstalledContentPath(0x010000000000003B, StorageId.BuiltInSystem, LibHac.Tools.FsSystem.NcaUtils.NcaContentType.Program);
                string filePath = VirtualFileSystem.SwitchPathToSystemPath(jitPath);

                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new InvalidSystemResourceException("JIT (010000000000003B) system title not found! The JIT will not work, provide the system archive to fix this error.");
                }

                Device.Current.LoadNca(filePath);

                // TODO: make service process Sm api accessible to services

                SmApi sm = new();

                int handle = 0;

                while (handle == 0)
                {
                    sm.GetServiceHandle(out handle, ServiceName.Encode("jit:u"));
                }
                
                Syscall.CloseHandle(handle);
            }

            return AmResult.Success;
        }
    }
}
