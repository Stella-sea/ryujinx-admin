using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Erpt;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Erpt.Erpt.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Erpt.Erpt
{
    class ErptServerManager : ServerManager
    {
        public ErptServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (ErptPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                ErptPortIndex.Session => AcceptImpl(server, new Session()),
                ErptPortIndex.Context => AcceptImpl(server, new Context()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
