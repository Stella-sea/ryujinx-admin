using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Err;
using Ryujinx.Horizon.Sdk.Err.Context;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Glue.Ectx.Ipc
{
    partial class ContextRegistrar : IContextRegistrar
    {
        [CmifCommand(0)] // 11.0.0+
        // Complete(nn::Result result, buffer<bytes, 5> raw_context) -> (i32 context_descriptor)
        public EctxResult Complete(EctxResult result, [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> rawContext, out int contextDescriptor)
        {
            contextDescriptor = 0; // TODO: return context_descriptor

            Logger.Stub?.PrintStub(LogClass.ServiceEctx, $"Result: {result}, rawContext: {Convert.ToHexString(rawContext)}" );

            return EctxResult.Success;
        }

    }
}
