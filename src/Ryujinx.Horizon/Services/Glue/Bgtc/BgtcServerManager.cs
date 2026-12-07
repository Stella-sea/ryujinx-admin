using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Bgtc;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Glue.Bgtc.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Glue.Bgtc
{
    class BgtcServerManager : ServerManager
    {
        public BgtcServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (BgtcPortIndex)portIndex switch
            {
                BgtcPortIndex.Task => AcceptImpl(server, new TaskServiceRoot()),
                BgtcPortIndex.StateControl => AcceptImpl(server, new StateControlService()),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
