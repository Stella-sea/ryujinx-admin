using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel.Types;
using Ryujinx.Horizon.Sdk.Nvdrv.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Memory;
using System;

namespace Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel
{
    internal class NvHostGpuDeviceFile : NvHostChannelDeviceFile
    {
#pragma warning disable IDE0052 // Remove unread private member
        private SystemEventType _smExceptionBptIntReportEvent;
        private SystemEventType _smExceptionBptPauseReportEvent;
        private SystemEventType _errorNotifierEvent;
#pragma warning restore IDE0052

        public NvHostGpuDeviceFile(IVirtualMemoryManager memory, ulong owner) : base(memory, owner)
        {
            Os.CreateSystemEvent(out _smExceptionBptIntReportEvent, EventClearMode.ManualClear, interProcess: true)
                .AbortOnFailure();
            Os.CreateSystemEvent(out _smExceptionBptPauseReportEvent, EventClearMode.ManualClear, interProcess: true)
                .AbortOnFailure();
            Os.CreateSystemEvent(out _errorNotifierEvent, EventClearMode.ManualClear, interProcess: true)
                .AbortOnFailure();
        }

        public override NvInternalResult Ioctl2(NvIoctl command, Span<byte> arguments, Span<byte> inlineInBuffer)
        {
            NvInternalResult result = NvInternalResult.NotImplemented;

            if (command.Type == NvIoctl.NvHostMagic)
            {
                switch (command.Number)
                {
                    case 0x1b:
                        result = CallIoctlMethod<SubmitGpfifoArguments, ulong>(SubmitGpfifoEx, arguments,
                            inlineInBuffer);
                        break;
                }
            }

            return result;
        }

        public override NvInternalResult QueryEvent(out int eventHandle, uint eventId)
        {
            // TODO: accurately represent and implement those events.
            eventHandle = eventId switch
            {
                0x1 => Os.GetReadableHandleOfSystemEvent(ref _smExceptionBptIntReportEvent),
                0x2 => Os.GetReadableHandleOfSystemEvent(ref _smExceptionBptPauseReportEvent),
                0x3 => Os.GetReadableHandleOfSystemEvent(ref _errorNotifierEvent),
                _ => 0,
            };
            return eventHandle != 0 ? NvInternalResult.Success : NvInternalResult.InvalidInput;
        }

        private NvInternalResult SubmitGpfifoEx(ref SubmitGpfifoArguments arguments, Span<ulong> inlineData)
        {
            return SubmitGpfifo(ref arguments, inlineData);
        }

        public override void Close()
        {
            Os.DestroySystemEvent(ref _smExceptionBptIntReportEvent);
            Os.DestroySystemEvent(ref _smExceptionBptPauseReportEvent);
            Os.DestroySystemEvent(ref _errorNotifierEvent);

            base.Close();
        }
    }
}
