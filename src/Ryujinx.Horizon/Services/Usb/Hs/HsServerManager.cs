using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Sdk.Usb.Hs;
using Ryujinx.Horizon.Services.Usb.Hs.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Usb.Hs
{
    class HsServerManager : ServerManager
    {
        public HsServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (HsPortIndex)portIndex switch
            {
                HsPortIndex.Admin => AcceptImpl(server, new ClientRootSession(false)),
                HsPortIndex.User => AcceptImpl(server, new ClientRootSession(true)),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
