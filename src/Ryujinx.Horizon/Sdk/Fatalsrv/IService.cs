using Ryujinx.Horizon.Sdk.Fatalsrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Fatalsrv
{
    interface IService : IServiceObject
    {
        public FatalResult ThrowFatal(FatalResult resultCode, ulong pid);
        public FatalResult ThrowFatalWithPolicy(FatalResult resultCode, FatalPolicy fatalPolicy, ulong pid);
        public FatalResult ThrowFatalWithCpuContext(
            FatalResult resultCode, 
            FatalPolicy fatalPolicy, 
            ulong pid,
            Span<byte> cpuContext);
    }
}
