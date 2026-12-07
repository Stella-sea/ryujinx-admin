using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Cmif;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Sdk.Timesrv.Types;
using Ryujinx.Horizon.Services;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv
{
    class TimeManagerApi : IDisposable
    {
        private const string TimeManagerName = "time:m";

        private int _sessionHandle;
        
        public TimeManagerApi()
        {
            ServiceBase.CurrentService.Sm.GetServiceHandle(out _sessionHandle, ServiceName.Encode(TimeManagerName)).AbortOnFailure();
        }

        public Result GetPscStaticService(out int staticServiceHandle, TimePermissions permissions)
        {
            uint requestId = permissions switch
            {
                TimePermissions.User => 0,
                TimePermissions.Admin => 5,
                TimePermissions.Repair => 6,
                _ => throw new ArgumentOutOfRangeException(nameof(permissions), permissions, null)
            };

            Result result = ServiceUtil.SendRequest(out CmifResponse response, _sessionHandle, requestId, sendPid: false, ReadOnlySpan<byte>.Empty);
            if (result.IsFailure())
            {
                staticServiceHandle = 0;

                return result;
            }

            staticServiceHandle = response.MoveHandles[0];

            return Result.Success;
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
