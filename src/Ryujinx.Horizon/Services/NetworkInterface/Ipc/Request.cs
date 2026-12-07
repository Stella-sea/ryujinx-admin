using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Nifm;
using Ryujinx.Horizon.Sdk.Nifm.Detail;
using Ryujinx.Horizon.Sdk.Nifm.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.NetworkInterface.Ipc
{
    partial class Request : IRequest, IDisposable
    {
        private SystemEventType _requestStateChangedEvent;
        private SystemEventType _event1;

#pragma warning disable IDE0052 // Remove unread private member
        private readonly uint _version;
#pragma warning restore IDE0052

        public Request(uint version)
        {
            Os.CreateSystemEvent(out _requestStateChangedEvent, EventClearMode.AutoClear, interProcess: true);
            Os.CreateSystemEvent(out _event1, EventClearMode.AutoClear, interProcess: true);

            _version = version;
        }

        [CmifCommand(0)]
        // GetRequestState() -> u32
        public NifmResult GetRequestState(out RequestState requestState)
        {
            requestState = Device.Current.EnableInternetAccess
                ? RequestState.Available
                : RequestState.Error;

            Logger.Stub?.PrintStub(LogClass.ServiceNifm);

            return NifmResult.Success;
        }

        [CmifCommand(1)]
        // GetResult()
        public NifmResult GetResult()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNifm);

            return GetResultImpl();
        }

        private NifmResult GetResultImpl()
        {
            return NifmResult.Success;
        }

        [CmifCommand(2)]
        // GetSystemEventReadableHandles() -> (handle<copy>, handle<copy>)
        public NifmResult GetSystemEventReadableHandles([CopyHandle] out int requestStateChangedEventHandle, [CopyHandle] out int event1Handle)
        {
            requestStateChangedEventHandle = Os.GetReadableHandleOfSystemEvent(ref _requestStateChangedEvent);
            event1Handle = Os.GetReadableHandleOfSystemEvent(ref _event1);

            return NifmResult.Success;
        }

        [CmifCommand(3)]
        // Cancel()
        public NifmResult Cancel()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNifm);

            return NifmResult.Success;
        }

        [CmifCommand(4)]
        // Submit()
        public NifmResult Submit()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNifm);

            return NifmResult.Success;
        }

        [CmifCommand(11)]
        // SetConnectionConfirmationOption(i8)
        public NifmResult SetConnectionConfirmationOption(byte option)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNifm);

            return NifmResult.Success;
        }

        [CmifCommand(21)]
        // GetAppletInfo(u32) -> (u32, u32, u32, buffer<bytes, 6>)
        public NifmResult GetAppletInfo(
            uint themeColor,
            out uint appletId,
            out uint libraryAppletMode,
            out uint size,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            appletId = 0;
            libraryAppletMode = 0;
            size = 0;
            
            Logger.Stub?.PrintStub(LogClass.ServiceNifm);

            NifmResult result = GetResultImpl();

            if (result == NifmResult.Success || (NifmResult)((int)result & 0x3fffff) == NifmResult.Unknown112)
            {
                return NifmResult.Unknown180;
            }

            // Returns appletId, libraryAppletMode, outSize and a buffer.
            // Returned applet ids- (0x19, 0xf, 0xe)
            // libraryAppletMode seems to be 0 for all applets supported.

            // TODO: check order
            appletId = 0xe; // Use error applet as default for now
            libraryAppletMode = 0;
            size = 0;

            return NifmResult.Success;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _requestStateChangedEvent);
                Os.DestroySystemEvent(ref _event1);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
