using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Lbl;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Cmif;
using Ryujinx.Horizon.Sdk.Visrv.Types;
using Ryujinx.Horizon.Services.Ptm.Apm.Ipc;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class CommonStateGetter : ICommonStateGetter, IDisposable
    {
        private readonly Manager _apmManagerServer;
        private readonly SystemManager _apmSystemManagerServer;

        private bool _vrModeEnabled;
#pragma warning disable CS0414, IDE0052 // Remove unread private member
        private bool _lcdBacklighOffEnabled;
        private bool _requestExitToLibraryAppletAtExecuteNextProgramEnabled;
#pragma warning restore CS0414, IDE0052
        private int _messageEventHandle;

        private readonly KEvent _acquiredSleepLockEvent;
        private int _acquiredSleepLockEventHandle;

        public CommonStateGetter()
        {
            _apmManagerServer = new Manager();
            _apmSystemManagerServer = new SystemManager();

            _acquiredSleepLockEvent = new KEvent();
        }

        [CmifCommand(0)]
        // GetEventHandle() -> handle<copy>
        public AmResult GetEventHandle([CopyHandle] out int eventHandle)
        {
            KEvent messageEvent = AmService.AppletManager.MessageEvent;

            if (_messageEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(messageEvent.ReadableEvent, out _messageEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _messageEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(1)]
        // ReceiveMessage() -> nn::am::AppletMessage
        public AmResult ReceiveMessage(out AppletMessage message)
        {
            if (!AmService.AppletManager.Messages.TryDequeue(out message))
            {
                return AmResult.NoMessages;
            }

            KEvent messageEvent = AmService.AppletManager.MessageEvent;

            // NOTE: Service checks if current states are different than the stored ones.
            //       Since we don't support any states for now, it's fine to check if there is still messages available.

            if (AmService.AppletManager.Messages.IsEmpty)
            {
                messageEvent.ReadableEvent.Clear();
            }
            else
            {
                messageEvent.ReadableEvent.Signal();
            }

            return AmResult.Success;
        }

        [CmifCommand(5)]
        // GetOperationMode() -> u8
        public AmResult GetOperationMode(out OperationMode mode)
        {
            mode = Device.Current.System.State.DockedMode
                ? OperationMode.Docked
                : OperationMode.Handheld;

            return AmResult.Success;
        }

        [CmifCommand(6)]
        // GetPerformanceMode() -> nn::apm::PerformanceMode
        public AmResult GetPerformanceMode(out PerformanceMode performanceMode)
        {
            return (AmResult)_apmManagerServer.GetPerformanceMode(out performanceMode);
        }

        [CmifCommand(8)]
        // GetBootMode() -> u8
        public AmResult GetBootMode(out byte bootMode)
        {
            bootMode = 0; //Unknown value.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(9)]
        // GetCurrentFocusState() -> u8
        public AmResult GetCurrentFocusState(out FocusState currentFocusState)
        {
            currentFocusState = AmService.AppletManager.FocusState;

            return AmResult.Success;
        }

        [CmifCommand(10)]
        // RequestToAcquireSleepLock()
        public AmResult RequestToAcquireSleepLock()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(13)]
        // GetAcquiredSleepLockEvent() -> handle<copy>
        public AmResult GetAcquiredSleepLockEvent([CopyHandle] out int eventHandle)
        {
            if (_acquiredSleepLockEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_acquiredSleepLockEvent.ReadableEvent, out _acquiredSleepLockEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _acquiredSleepLockEventHandle;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(50)] // 3.0.0+
        // IsVrModeEnabled() -> b8
        public AmResult IsVrModeEnabled(out bool enabled)
        {
            enabled = _vrModeEnabled;

            return AmResult.Success;
        }

        [CmifCommand(51)] // 3.0.0+
        // SetVrModeEnabled(b8)
        public AmResult SetVrModeEnabled(bool enabled)
        {
            bool vrModeEnabled = enabled;

            UpdateVrMode(vrModeEnabled);

            return AmResult.Success;
        }

        [CmifCommand(52)] // 4.0.0+
        // SetLcdBacklighOffEnabled(b8)
        public AmResult SetLcdBacklighOffEnabled(bool enabled)
        {
            // NOTE: Service sets a private field here, maybe this field is used somewhere else to turned off the backlight.
            //       Since we don't support backlight, it's fine to do nothing.

            _lcdBacklighOffEnabled = enabled;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(53)] // 7.0.0+
        // BeginVrModeEx()
        public AmResult BeginVrModeEx()
        {
            UpdateVrMode(true);

            return AmResult.Success;
        }

        [CmifCommand(54)] // 7.0.0+
        // EndVrModeEx()
        public AmResult EndVrModeEx()
        {
            UpdateVrMode(false);

            return AmResult.Success;
        }

        private void UpdateVrMode(bool vrModeEnabled)
        {
            if (_vrModeEnabled == vrModeEnabled)
            {
                return;
            }

            _vrModeEnabled = vrModeEnabled;

            using LblApi lblApi = new();

            if (vrModeEnabled)
            {
                lblApi.EnableVrMode().AbortOnFailure();
            }
            else
            {
                lblApi.DisableVrMode().AbortOnFailure();
            }

            // TODO: It signals an internal event of ICommonStateGetter. We have to determine where this event is used.
        }

        [CmifCommand(60)] // 3.0.0+
        // GetDefaultDisplayResolution() -> (u32, u32)
        public AmResult GetDefaultDisplayResolution(out uint width, out uint height)
        {
            // NOTE: Original service calls IOperationModeManager::GetDefaultDisplayResolution of omm service.
            //       IOperationModeManager::GetDefaultDisplayResolution of omm service call IManagerDisplayService::GetDisplayResolution of vi service.
            (ulong w, ulong h) = AndroidSurfaceComposerClient.GetDisplayInfo();

            width = (uint)w;
            height = (uint)h;
            
            return AmResult.Success;
        }

        [CmifCommand(61)] // 3.0.0+
        // GetDefaultDisplayResolutionChangeEvent() -> handle<copy>
        public AmResult GetDefaultDisplayResolutionChangeEvent([CopyHandle] out int eventHandle)
        {
            // NOTE: Original service calls IOperationModeManager::GetDefaultDisplayResolutionChangeEvent of omm service.

            using ServiceApi serviceApi = new("omm");

            serviceApi.CallCmifCommand(12, sendPid: false, Span<byte>.Empty, [], out CmifResponse response);
            
            eventHandle = response.CopyHandles[0];

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(62)] // 4.0.0+
        // GetHdcpAuthenticationState() -> s32 state
        public AmResult GetHdcpAuthenticationState(out uint state)
        {
            state = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(66)] // 6.0.0+
        // SetCpuBoostMode(u32 cpu_boost_mode)
        public AmResult SetCpuBoostMode(CpuBoostMode cpuBoostMode)
        {
            if (cpuBoostMode > CpuBoostMode.BoostCPU)
            {
                return AmResult.InvalidParameters;
            }

            _apmSystemManagerServer.SetCpuBoostMode(cpuBoostMode);

            // TODO: It signals an internal event of ICommonStateGetter. We have to determine where this event is used.

            return AmResult.Success;
        }

        [CmifCommand(91)] // 7.0.0+
        // GetCurrentPerformanceConfiguration() -> nn::apm::PerformanceConfiguration
        public AmResult GetCurrentPerformanceConfiguration(out PerformanceConfiguration performanceConfiguration)
        {
            return (AmResult)_apmSystemManagerServer.GetCurrentPerformanceConfiguration(out performanceConfiguration);
        }

        [CmifCommand(300)] // 9.0.0+
        // GetSettingsPlatformRegion() -> u8
        public AmResult GetSettingsPlatformRegion(out PlatformRegion platformRegion)
        {
            // FIXME: Call set:sys GetPlatformRegion
            platformRegion = Device.Current.System.State.DesiredRegionCode == (uint)RegionCode.China ? PlatformRegion.China : PlatformRegion.Global;

            return AmResult.Success;
        }

        [CmifCommand(900)] // 11.0.0+
        // SetRequestExitToLibraryAppletAtExecuteNextProgramEnabled()
        public AmResult SetRequestExitToLibraryAppletAtExecuteNextProgramEnabled()
        {
            // TODO : Find where the field is used.
            _requestExitToLibraryAppletAtExecuteNextProgramEnabled = true;

            return AmResult.Success;
        }

        public void Dispose()
        {
            if (_acquiredSleepLockEventHandle != 0)
            {
                Horizon.GetCurrentProcess().HandleTable.CloseHandle(_acquiredSleepLockEventHandle);
                _acquiredSleepLockEventHandle = 0;
            }
        }
    }
}
