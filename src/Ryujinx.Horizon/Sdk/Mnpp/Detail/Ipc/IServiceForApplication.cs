using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Mnpp.Detail.Ipc
{
    interface IServiceForApplication : IServiceObject
    {
        public MnppResult Initialize(ulong pid, ulong pidPlaceholder);
        public MnppResult SendRawTelemetryData(Uid userId, Span<byte> titleId);
    }
}
