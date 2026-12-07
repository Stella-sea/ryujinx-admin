using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Ldr;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Loader.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Loader
{
    class LoaderServerManager : ServerManager
    {
        public LoaderServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (LoaderPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                LoaderPortIndex.ProcessManager => AcceptImpl(server, new ProcessManagerInterface()),
                LoaderPortIndex.Shell          => AcceptImpl(server, new ShellInterface()),
                LoaderPortIndex.DebugMonitor   => AcceptImpl(server, new DebugMonitorInterface()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
