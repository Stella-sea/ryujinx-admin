using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Sf.Cmif;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services;
using System;
using System.Runtime.CompilerServices;

namespace Ryujinx.Horizon.Sdk.Arp
{
    public class ArpApi : IDisposable
    {
        private const string ArpRName = "arp:r";

        private readonly HeapAllocator _allocator;
        private int _sessionHandle;

        public ArpApi()
        {
            _allocator = ServiceBase.CurrentService.Allocator;
            ServiceBase.CurrentService.Sm.GetServiceHandle(out _sessionHandle, ServiceName.Encode(ArpRName)).AbortOnFailure();
        }

        public Result GetApplicationInstanceId(out ulong applicationInstanceId, ulong applicationPid)
        {
            Span<byte> data = stackalloc byte[8];
            SpanWriter writer = new(data);

            writer.Write(applicationPid);

            Result result = ServiceUtil.SendRequest(out CmifResponse response, _sessionHandle, 3, sendPid: false, data);
            if (result.IsFailure())
            {
                applicationInstanceId = 0;

                return result;
            }

            SpanReader reader = new(response.Data);

            applicationInstanceId = reader.Read<ulong>();

            return Result.Success;
        }

        public Result GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, ulong applicationInstanceId)
        {
            applicationLaunchProperty = default;

            Span<byte> data = stackalloc byte[8];
            SpanWriter writer = new(data);

            writer.Write(applicationInstanceId);

            Result result = ServiceUtil.SendRequest(out CmifResponse response, _sessionHandle, 0, sendPid: false, data);
            if (result.IsFailure())
            {
                return result;
            }

            SpanReader reader = new(response.Data);

            applicationLaunchProperty = reader.Read<ApplicationLaunchProperty>();

            return Result.Success;
        }

        public Result GetApplicationControlProperty(out ApplicationControlProperty applicationControlProperty, ulong applicationInstanceId)
        {
            applicationControlProperty = default;

            Span<byte> data = stackalloc byte[8];
            SpanWriter writer = new(data);

            writer.Write(applicationInstanceId);

            ulong bufferSize = (ulong)Unsafe.SizeOf<ApplicationControlProperty>();
            ulong bufferAddress = _allocator.Allocate(bufferSize);

            Result result = ServiceUtil.SendRequest(
                out CmifResponse _,
                _sessionHandle,
                1,
                sendPid: false,
                data,
                [HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize],
                [new PointerAndSize(bufferAddress, bufferSize)]);

            if (result.IsFailure())
            {
                return result;
            }

            applicationControlProperty = Horizon.GetCurrentProcess().CpuMemory.Read<ApplicationControlProperty>(bufferAddress);

            _allocator.Free(bufferAddress, bufferSize);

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
