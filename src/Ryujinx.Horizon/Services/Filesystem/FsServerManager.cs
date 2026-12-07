using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Filesystem.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Filesystem
{
    class FsServerManager : ServerManager
    {
        public FsServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (FsPortIndex)portIndex switch
            {
#pragma warning disable IDE0055 // Disable formatting
                FsPortIndex.Server          => AcceptImpl(server, new FileSystemProxy()),
                FsPortIndex.ProgramRegistry => AcceptImpl(server, new ProgramRegistry()),
                FsPortIndex.Loader          => AcceptImpl(server, new FileSystemProxyForLoader()),
#pragma warning restore IDE0055
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
