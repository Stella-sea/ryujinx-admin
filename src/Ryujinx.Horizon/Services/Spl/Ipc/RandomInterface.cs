using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Spl;
using Ryujinx.Horizon.Sdk.Spl.Detail;
using System;
using System.Security.Cryptography;

namespace Ryujinx.Horizon.Services.Spl.Ipc
{
    partial class RandomInterface : IRandomInterface, IDisposable
    {
        private readonly RandomNumberGenerator _rng;

        public RandomInterface()
        {
            _rng = RandomNumberGenerator.Create();
        }

        [CmifCommand(0)]
        // GetRandomBytes() -> buffer<unknown, 6>
        public SplResult GetRandomBytes([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> randomBytes)
        {
            _rng.GetBytes(randomBytes);

            return SplResult.Success;
        }

        protected virtual void Dispose(bool isDisposing)
        {
            if (isDisposing)
            {
                _rng.Dispose();
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
