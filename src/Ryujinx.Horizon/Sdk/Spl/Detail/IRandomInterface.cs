using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Spl.Detail
{
    interface IRandomInterface : IServiceObject
    {
        public SplResult GetRandomBytes(Span<byte> randomBytes);
    }
}
