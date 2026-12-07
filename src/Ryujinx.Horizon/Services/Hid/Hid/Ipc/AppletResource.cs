using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Hid.Hid.Ipc
{
    partial class AppletResource : IAppletResource
    {
        private readonly KSharedMemory _hidSharedMem;
        private int _hidSharedMemHandle;

        public AppletResource(KSharedMemory hidSharedMem)
        {
            _hidSharedMem = hidSharedMem;
        }

        [CmifCommand(0)]
        // GetSharedMemoryHandle() -> handle<copy>
        public HidResult GetSharedMemoryHandle([CopyHandle] out int handle)
        {
            if (_hidSharedMemHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_hidSharedMem, out _hidSharedMemHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            handle = _hidSharedMemHandle;

            return HidResult.Success;
        }
    }
}
