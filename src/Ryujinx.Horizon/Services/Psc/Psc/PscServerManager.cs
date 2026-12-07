using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Psc;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Psc.Psc.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Psc.Psc
{
    class PscServerManager : ServerManager
    {
        public PscServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (PscPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                PscPortIndex.Control => AcceptImpl(server, new PmControl()),
                PscPortIndex.Manager => AcceptImpl(server, new PmService()),
                PscPortIndex.Lock    => AcceptImpl(server, new PmStateLock()),
                _                    => throw new ArgumentOutOfRangeException(nameof(portIndex)),
#pragma warning restore IDE0055
            };
        }
    }
}
