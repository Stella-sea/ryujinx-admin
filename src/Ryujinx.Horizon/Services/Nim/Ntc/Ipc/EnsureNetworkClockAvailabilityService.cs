using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Ntc.Detail.Service;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv;
using System;

namespace Ryujinx.Horizon.Services.Nim.Ntc.Ipc
{
    partial class EnsureNetworkClockAvailabilityService : IEnsureNetworkClockAvailabilityService, IDisposable
    {
        private SystemEventType _finishNotificationEvent;
        private NimResult _taskNimResult;

        public EnsureNetworkClockAvailabilityService()
        {
            Os.CreateSystemEvent(out _finishNotificationEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
            _taskNimResult = NimResult.Success;

            // NOTE: The service starts a thread that polls Nintendo NTP server and syncs the time with it.
            //       Additionnally it gets and uses some settings too:
            //       autonomic_correction_interval_seconds, autonomic_correction_failed_retry_interval_seconds,
            //       autonomic_correction_immediate_try_count_max, autonomic_correction_immediate_try_interval_milliseconds
        }

        [CmifCommand(0)]
        // StartTask()
        public NimResult StartTask()
        {
            if (!Device.Current.EnableInternetAccess)
            {
                return (NimResult)TimeResult.NetworkTimeNotAvailable;
            }

            // NOTE: Since we don't support the Nintendo NTP server, we can signal the event now to confirm the update task is done.
            Os.SignalSystemEvent(ref _finishNotificationEvent);

            Logger.Stub?.PrintStub(LogClass.ServiceNtc);

            return NimResult.Success;
        }

        [CmifCommand(1)]
        // GetFinishNotificationEvent() -> handle<copy>
        public NimResult GetFinishNotificationEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _finishNotificationEvent);

            return NimResult.Success;
        }

        [CmifCommand(2)]
        // GetResult()
        public NimResult GetResult()
        {
            return _taskNimResult;
        }

        [CmifCommand(3)]
        // Cancel()
        public NimResult Cancel()
        {
            // NOTE: The update task should be canceled here.
            Os.SignalSystemEvent(ref _finishNotificationEvent);

            _taskNimResult = (NimResult)TimeResult.NetworkTimeTaskCanceled;

            Logger.Stub?.PrintStub(LogClass.ServiceNtc);

            return NimResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _finishNotificationEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
