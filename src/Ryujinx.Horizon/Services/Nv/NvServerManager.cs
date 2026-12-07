using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Nvdrv;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Nv.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Nv
{
    class NvServerManager : ServerManager
    {
        public NvServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (NvPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                NvPortIndex.Debug       => AcceptImpl(server, new NvDrvDebugFSServices()),
                NvPortIndex.GemControl  => AcceptImpl(server, new NvGemControl()),
                NvPortIndex.GemCoreDump => AcceptImpl(server, new NvGemCoreDump()),
                NvPortIndex.Application => AcceptImpl(server, new NvDrvServices(0xA83B)),
                NvPortIndex.Applet      => AcceptImpl(server, new NvDrvServices(0x10A9)),
                NvPortIndex.System      => AcceptImpl(server, new NvDrvServices(0x439E)),
                NvPortIndex.Factory     => AcceptImpl(server, new NvDrvServices(0xFFFFFFFF)),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
