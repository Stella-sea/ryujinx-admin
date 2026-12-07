using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Mnpp;
using Ryujinx.Horizon.Sdk.Mnpp.Detail.Ipc;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Bcat.Mnpp.Ipc
{
    partial class ServiceForApplication : IServiceForApplication
    {
        [CmifCommand(0)]
        // Initialize(pid)
        public MnppResult Initialize([ClientProcessId] ulong pid, ulong pidPlaceholder)
        {
            // TODO: Service calls set:sys GetPlatformRegion.
            //       If the result == 1 (China) it calls arp:r GetApplicationInstanceId and GetApplicationLaunchProperty to get the title id and store it internally.
            //       If not, it does nothing.

            Logger.Stub?.PrintStub(LogClass.ServiceMnpp, new { pid });

            return MnppResult.Success;
        }

        [CmifCommand(1)]
        // SendRawTelemetryData(nn::account::Uid user_id, buffer<bytes, 5> title_id)
        public MnppResult SendRawTelemetryData(Uid userId, [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> titleIdBuffer)
        {
            // TODO: Service calls set:sys GetPlatformRegion.
            //       If the result != 1 (China) it returns ResultCode.Success.

            if (userId == default)
            {
                return MnppResult.InvalidArgument;
            }

            if (titleIdBuffer.Length <= 64)
            {
                string titleId = StringUtils.ReadAsciiString(titleIdBuffer, out _);

                // TODO: The service stores the titleId internally and seems proceed to some telemetry for China, which is not needed here.

                Logger.Stub?.PrintStub(LogClass.ServiceMnpp, new { userId, titleId });

                return MnppResult.Success;
            }

            Logger.Stub?.PrintStub(LogClass.ServiceMnpp, new { userId });

            return MnppResult.InvalidBufferSize;
        }
    }
}
