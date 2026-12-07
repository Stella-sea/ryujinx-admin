using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Mnpp;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Bcat.Mnpp.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Bcat.Mnpp
{
    class MnppServerManager : ServerManager
    {
        public MnppServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (MnppPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                MnppPortIndex.Application => AcceptImpl(server, new ServiceForApplication()),
                MnppPortIndex.System      => AcceptImpl(server, new ServiceForSystem()),
                MnppPortIndex.Web         => AcceptImpl(server, new ServiceForWebBrowser()),
                _                         => throw new ArgumentOutOfRangeException(nameof(portIndex)),
#pragma warning restore IDE0055
            };
        }
    }
}
