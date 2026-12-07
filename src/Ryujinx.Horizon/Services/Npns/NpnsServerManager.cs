using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Npns;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Npns.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Npns
{
    class NpnsServerManager : ServerManager
    {
        public NpnsServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (NpnsPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                NpnsPortIndex.User   => AcceptImpl(server, new NpnsUser()),
                NpnsPortIndex.System => AcceptImpl(server, new NpnsSystem()),
                NpnsPortIndex.Admin  => AcceptImpl(server, new NpnsAdministrator()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
