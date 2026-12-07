using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class DisplayController : IDisplayController
    {
        private readonly KTransferMemory _transferMem;
        private bool _lastApplicationCaptureBufferAcquired;
        private bool _callerAppletCaptureBufferAcquired;

        public DisplayController()
        {
            _transferMem = AmService.AppletManager.AppletCaptureBufferTransfer;
        }

        [CmifCommand(8)] // 2.0.0+
        // TakeScreenShotOfOwnLayer(b8, s32)
        public AmResult TakeScreenShotOfOwnLayer(bool unknown1, int unknown2)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm, new { unknown1, unknown2 });

            return AmResult.Success;
        }

        [CmifCommand(11)]
        // ReleaseLastApplicationCaptureBuffer()
        public AmResult ReleaseLastApplicationCaptureBuffer()
        {
            if (!_lastApplicationCaptureBufferAcquired)
            {
                return AmResult.BufferNotAcquired;
            }

            _lastApplicationCaptureBufferAcquired = false;

            return AmResult.Success;
        }

        [CmifCommand(15)]
        // ReleaseCallerAppletCaptureBuffer()
        public AmResult ReleaseCallerAppletCaptureBuffer()
        {
            if (!_callerAppletCaptureBufferAcquired)
            {
                return AmResult.BufferNotAcquired;
            }

            _callerAppletCaptureBufferAcquired = false;

            return AmResult.Success;
        }

        [CmifCommand(16)]
        // AcquireLastApplicationCaptureBufferEx() -> (b8, handle<copy>)
        public AmResult AcquireLastApplicationCaptureBufferEx(out bool acquired, [CopyHandle] out int transferMemoryHandle)
        {
            acquired = false;
            transferMemoryHandle = 0;
            
            if (_lastApplicationCaptureBufferAcquired)
            {
                return AmResult.BufferAlreadyAcquired;
            }

            if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_transferMem, out transferMemoryHandle) != Result.Success)
            {
                throw new InvalidOperationException("Out of handles!");
            }

            _lastApplicationCaptureBufferAcquired = acquired = true;

            return AmResult.Success;
        }

        [CmifCommand(18)]
        // AcquireCallerAppletCaptureBufferEx() -> (b8, handle<copy>)
        public AmResult AcquireCallerAppletCaptureBufferEx(out bool acquired, [CopyHandle] out int transferMemoryHandle)
        {
            acquired = false;
            transferMemoryHandle = 0;
            
            if (_callerAppletCaptureBufferAcquired)
            {
                return AmResult.BufferAlreadyAcquired;
            }

            if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_transferMem, out transferMemoryHandle) != Result.Success)
            {
                throw new InvalidOperationException("Out of handles!");
            }

            _lastApplicationCaptureBufferAcquired = acquired = true;

            return AmResult.Success;
        }
    }
}
