using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Sdk.Usb.Pm;
using Ryujinx.Horizon.Services.Usb.Pm.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Usb.Pm
{
    class PmServerManager : ServerManager
    {
        public PmServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (PmPortIndex)portIndex switch
            {
                PmPortIndex.Pm => AcceptImpl(server, new PmService()),
                PmPortIndex.Obsv => AcceptImpl(server, new PmObserverService()),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
