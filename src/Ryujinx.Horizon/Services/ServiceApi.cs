using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk;
using Ryujinx.Horizon.Sdk.Sf.Cmif;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using System;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Services
{
    public class ServiceApi : IDisposable
    {
        private int _sessionHandle;

        public ServiceApi(string serviceName)
        {
            ServiceBase.CurrentService.Sm.GetServiceHandle(out _sessionHandle, ServiceName.Encode(serviceName)).AbortOnFailure();
        }

        internal Result CallCmifCommand(uint requestId, bool sendPid, Span<byte> data, ReadOnlySpan<(HipcBufferFlags, PointerAndSize)> bufferData, out CmifResponse response)
        {
            List<HipcBufferFlags> flags = new();
            List<PointerAndSize> buffers = new();
            
            foreach ((HipcBufferFlags, PointerAndSize) buf in bufferData)
            {
                flags.Add(buf.Item1);
                buffers.Add(buf.Item2);
            }
            
            return ServiceUtil.SendRequest(out response, _sessionHandle, requestId, sendPid, data, flags.ToArray(), buffers.ToArray());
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
