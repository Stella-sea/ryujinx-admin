using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Olsc;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Olsc.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Olsc
{
    class OlscServerManager : ServerManager
    {
        public OlscServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (OlscPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                OlscPortIndex.System => AcceptImpl(server, new OlscServiceForSystemService()),
                OlscPortIndex.User   => AcceptImpl(server, new OlscServiceForApplication()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
