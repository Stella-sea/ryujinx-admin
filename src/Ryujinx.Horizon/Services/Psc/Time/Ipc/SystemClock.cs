using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Detail.Service;
using System;

namespace Ryujinx.Horizon.Services.Psc.Time.Ipc
{
    partial class SystemClock : ISystemClock, IDisposable
    {
        private readonly SystemClockCore _clockCore;
        private readonly bool _writePermission;
        private readonly bool _bypassUninitializedClock;
        private SystemEventType _operationEvent;

        public SystemClock(SystemClockCore clockCore, bool writePermission, bool bypassUninitializedClock)
        {
            _clockCore = clockCore;
            _writePermission = writePermission;
            _bypassUninitializedClock = bypassUninitializedClock;
            Os.CreateSystemEvent(out _operationEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        [CmifCommand(0)]
        // GetCurrentTime() -> nn::time::PosixTime
        public TimeResult GetCurrentTime(out long posixTime)
        {
            posixTime = 0;
            
            if (!_bypassUninitializedClock && !_clockCore.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            TimeResult result = _clockCore.GetCurrentTime(out posixTime);

            return result;
        }

        [CmifCommand(1)]
        // SetCurrentTime(nn::time::PosixTime)
        public TimeResult SetCurrentTime(long posixTime)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            if (!_bypassUninitializedClock && !_clockCore.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            return _clockCore.SetCurrentTime(posixTime);
        }

        [CmifCommand(2)]
        // GetClockContext() -> nn::time::SystemClockContext
        public TimeResult GetSystemClockContext(out SystemClockContext systemClockContext)
        {
            systemClockContext = default;
            
            if (!_bypassUninitializedClock && !_clockCore.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            TimeResult result = _clockCore.GetClockContext(out systemClockContext);

            return result;
        }

        [CmifCommand(3)]
        // SetClockContext(nn::time::SystemClockContext)
        public TimeResult SetSystemClockContext(SystemClockContext systemClockContext)
        {
            if (!_writePermission)
            {
                return TimeResult.PermissionDenied;
            }

            if (!_bypassUninitializedClock && !_clockCore.IsInitialized())
            {
                return TimeResult.UninitializedClock;
            }

            TimeResult result = _clockCore.SetSystemClockContext(systemClockContext);

            return result;
        }

        [CmifCommand(4)] // 9.0.0+
        // GetOperationEventReadableHandle() -> handle<copy>
        public TimeResult GetOperationEventReadableHandle([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _operationEvent);

            return TimeResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _operationEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
