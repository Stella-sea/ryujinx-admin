using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services;
using System;

namespace Ryujinx.Horizon.Sdk.Lbl
{
    public class LblApi : IDisposable
    {
        private const string LblName = "lbl";

        private int _sessionHandle;

        public LblApi()
        {
            ServiceBase.CurrentService.Sm.GetServiceHandle(out _sessionHandle, ServiceName.Encode(LblName)).AbortOnFailure();
        }

        public Result EnableVrMode()
        {
            return ServiceUtil.SendRequest(out _, _sessionHandle, 26, sendPid: false, ReadOnlySpan<byte>.Empty);
        }

        public Result DisableVrMode()
        {
            return ServiceUtil.SendRequest(out _, _sessionHandle, 27, sendPid: false, ReadOnlySpan<byte>.Empty);
        }

        public void Dispose()
        {
            if (_sessionHandle != 0)
            {
                Syscall.CloseHandle(_sessionHandle);

                _sessionHandle = 0;
            }

            GC.SuppressFinalize(this);
        }
    }
}
