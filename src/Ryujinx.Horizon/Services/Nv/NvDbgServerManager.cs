using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Nvdrv;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Nv.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Nv
{
    class NvDbgServerManager : ServerManager
    {
        public NvDbgServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (NvPortIndex)portIndex switch
            {
                NvPortIndex.Debug => AcceptImpl(server, new NvDrvDebugSvcServices()),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
