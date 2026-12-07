using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Cmif;
using Ryujinx.Horizon.Sdk.Sm.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Sm
{
    public class SmApi : IDisposable
    {
        private const string SmName = "sm:";

        private int _portHandle;

        public Result Initialize()
        {
            Result result = Syscall.ConnectToNamedPort(out int portHandle, SmName);

            while (result == KernelResult.NotFound)
            {
                Syscall.SleepThread(50000000L);
                result = Syscall.ConnectToNamedPort(out portHandle, SmName);
            }

            if (result.IsFailure())
            {
                return result;
            }

            _portHandle = portHandle;

            return RegisterClient();
        }

        private Result RegisterClient()
        {
            return ServiceUtil.SendTipcRequest(out _, _portHandle, 0, sendPid: true, ReadOnlySpan<byte>.Empty);
        }

        public Result GetServiceHandle(out int handle, ServiceName name)
        {
            Span<byte> data = stackalloc byte[8];

            SpanWriter writer = new(data);

            writer.Write(name);

            Result result = ServiceUtil.SendTipcRequest(out CmifResponse response, _portHandle, 1, sendPid: false, data);

            if (result.IsFailure())
            {
                handle = 0;

                return result;
            }

            handle = response.MoveHandles[0];

            return Result.Success;
        }

        public Result RegisterService(out int handle, ServiceName name, int maxSessions, bool isLight)
        {
            Span<byte> data = stackalloc byte[13];

            SpanWriter writer = new(data);

            writer.Write(name);
            writer.Write(maxSessions);
            writer.Write(isLight);

            Result result = ServiceUtil.SendTipcRequest(out CmifResponse response, _portHandle, 2, sendPid: false, data);

            if (result.IsFailure())
            {
                handle = 0;

                return result;
            }

            handle = response.MoveHandles[0];

            return Result.Success;
        }

        public Result UnregisterService(ServiceName name)
        {
            Span<byte> data = stackalloc byte[8];

            SpanWriter writer = new(data);

            writer.Write(name);

            return ServiceUtil.SendTipcRequest(out _, _portHandle, 3, sendPid: false, data);
        }

        public void Dispose()
        {
            if (_portHandle != 0)
            {
                Syscall.CloseHandle(_portHandle);

                _portHandle = 0;
            }

            GC.SuppressFinalize(this);
        }
    }
}
