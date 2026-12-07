using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Pm;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.ProcessManager.Ipc;
using System;

namespace Ryujinx.Horizon.Services.ProcessManager
{
    class ProcessManagerServerManager : ServerManager
    {
        public ProcessManagerServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (PmPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                PmPortIndex.Shell        => AcceptImpl(server, new ShellInterface()),
                PmPortIndex.DebugMonitor => AcceptImpl(server, new DebugMonitorInterface()),
                PmPortIndex.BootMode     => AcceptImpl(server, new BootModeInterface()),
                PmPortIndex.Info         => AcceptImpl(server, new InformationInterface()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
