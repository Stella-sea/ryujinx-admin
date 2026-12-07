using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Err.Context
{
    interface IContextRegistrar : IServiceObject
    {
        public EctxResult Complete(EctxResult result, Span<byte> rawContext, out int contextDescriptor);
    }
}
