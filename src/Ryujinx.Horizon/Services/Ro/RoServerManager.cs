using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Ro;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Ro.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Ro
{
    class RoServerManager : ServerManager
    {
        public RoServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (RoPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                RoPortIndex.RoDmnt   => AcceptImpl(server, new DebugMonitorInterface()),
                RoPortIndex.LoaderRo => AcceptImpl(server, new RoInterface()),
                RoPortIndex.Ro1      => AcceptImpl(server, new RoInterface()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
