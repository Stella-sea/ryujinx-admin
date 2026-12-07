using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Sdk.Socket;
using Ryujinx.Horizon.Sdk.Socket.Types;
using System;

namespace Ryujinx.Horizon.Services.Sockets.Bsd
{
    class BsdServerManager : ServerManager
    {
        private bool _system;
        
        public BsdServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions, bool system) : base(allocator, sm, maxPorts, options, maxSessions)
        {
            _system = system;
        }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (BsdPortIndex)portIndex switch
            {
                BsdPortIndex.Admin => AcceptImpl(server, new Ipc.Client(BsdServicePermissionLevel.Admin)),
                BsdPortIndex.User when !_system => AcceptImpl(server, new Ipc.Client(BsdServicePermissionLevel.User)),
                BsdPortIndex.User when _system => AcceptImpl(server, new Ipc.Client(BsdServicePermissionLevel.System)),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
