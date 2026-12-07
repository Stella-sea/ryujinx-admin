using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Eupld;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Eupld.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Eupld
{
    class EupldServerManager : ServerManager
    {
        public EupldServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (EupldPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                EupldPortIndex.Request => AcceptImpl(server, new Control()),
                EupldPortIndex.Control => AcceptImpl(server, new Request()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
