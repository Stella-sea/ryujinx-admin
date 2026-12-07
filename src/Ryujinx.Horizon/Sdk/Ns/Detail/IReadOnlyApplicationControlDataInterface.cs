using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Ns.Detail
{
    interface IReadOnlyApplicationControlDataInterface : IServiceObject
    {
        public NsResult GetApplicationControlData(ApplicationControlSource source, ulong titleId, out uint actualSize, Span<byte> buffer);
    }
}
