using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Btm;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Btm.Ipc
{
    partial class BtmUserCore : IBtmUserCore, IDisposable
    {
        private SystemEventType _bleScanEvent;
        private int _bleScanEventHandle;

        private SystemEventType _bleConnectionEvent;
        private int _bleConnectionEventHandle;

        private SystemEventType _bleServiceDiscoveryEvent;
        private int _bleServiceDiscoveryEventHandle;

        private SystemEventType _bleMtuConfigEvent;
        private int _bleMtuConfigEventHandle;

        [CmifCommand(0)] // 5.0.0+
        // AcquireBleScanEvent() -> (byte<1>, handle<copy>)
        public BtmResult AcquireBleScanEvent(out bool success, [CopyHandle] out int handle)
        {
            Result result = Result.Success;

            if (_bleScanEventHandle == 0)
            {
                result = Os.CreateSystemEvent(out _bleScanEvent, EventClearMode.AutoClear, interProcess: true);

                _bleScanEventHandle = Os.GetReadableHandleOfSystemEvent(ref _bleScanEvent);

                if (result != Result.Success)
                {
                    // NOTE: We use a Logging instead of an exception because the call return a boolean if succeed or not.
                    Logger.Error?.Print(LogClass.ServiceBsd, "Out of handles!");
                }
            }

            handle = _bleScanEventHandle;

            success = result == Result.Success;

            return BtmResult.Success;
        }

        [CmifCommand(17)] // 5.0.0+
        // AcquireBleConnectionEvent() -> (byte<1>, handle<copy>)
        public BtmResult AcquireBleConnectionEvent(out bool success, [CopyHandle] out int handle)
        {
            Result result = Result.Success;

            if (_bleConnectionEventHandle == 0)
            {
                result = Os.CreateSystemEvent(out _bleConnectionEvent, EventClearMode.AutoClear, interProcess: true);

                _bleConnectionEventHandle = Os.GetReadableHandleOfSystemEvent(ref _bleConnectionEvent);

                if (result != Result.Success)
                {
                    // NOTE: We use a Logging instead of an exception because the call return a boolean if succeed or not.
                    Logger.Error?.Print(LogClass.ServiceBsd, "Out of handles!");
                }
            }

            handle = _bleScanEventHandle;

            success = result == Result.Success;

            return BtmResult.Success;
        }

        [CmifCommand(26)] // 5.0.0+
        // AcquireBleServiceDiscoveryEvent() -> (byte<1>, handle<copy>)
        public BtmResult AcquireBleServiceDiscoveryEvent(out bool success, [CopyHandle] out int handle)
        {
            Result result = Result.Success;

            if (_bleServiceDiscoveryEventHandle == 0)
            {
                result = Os.CreateSystemEvent(out _bleServiceDiscoveryEvent, EventClearMode.AutoClear, interProcess: true);

                _bleServiceDiscoveryEventHandle = Os.GetReadableHandleOfSystemEvent(ref _bleServiceDiscoveryEvent);

                if (result != Result.Success)
                {
                    // NOTE: We use a Logging instead of an exception because the call return a boolean if succeed or not.
                    Logger.Error?.Print(LogClass.ServiceBsd, "Out of handles!");
                }
            }

            handle = _bleScanEventHandle;

            success = result == Result.Success;

            return BtmResult.Success;
        }

        [CmifCommand(33)] // 5.0.0+
        // AcquireBleMtuConfigEvent() -> (byte<1>, handle<copy>)
        public BtmResult AcquireBleMtuConfigEvent(out bool success, [CopyHandle] out int handle)
        {
            Result result = Result.Success;

            if (_bleMtuConfigEventHandle == 0)
            {
                result = Os.CreateSystemEvent(out _bleMtuConfigEvent, EventClearMode.AutoClear, interProcess: true);

                _bleMtuConfigEventHandle = Os.GetReadableHandleOfSystemEvent(ref _bleMtuConfigEvent);
                
                if (result != Result.Success)
                {
                    // NOTE: We use a Logging instead of an exception because the call return a boolean if succeed or not.
                    Logger.Error?.Print(LogClass.ServiceBsd, "Out of handles!");
                }
            }

            handle = _bleScanEventHandle;

            success = result == Result.Success;

            return BtmResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _bleScanEvent);
                Os.DestroySystemEvent(ref _bleConnectionEvent);
                Os.DestroySystemEvent(ref _bleServiceDiscoveryEvent);
                Os.DestroySystemEvent(ref _bleMtuConfigEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
