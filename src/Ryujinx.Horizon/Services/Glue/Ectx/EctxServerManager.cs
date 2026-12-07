using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Err;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Services.Glue.Ectx.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Glue.Ectx
{
    class EctxServerManager : ServerManager
    {
        public EctxServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (EctxPortIndex)portIndex switch
            {
                EctxPortIndex.Writer => AcceptImpl(server, new WriterForSystem()),
                EctxPortIndex.Reader => AcceptImpl(server, new ReaderForSystem()),
                EctxPortIndex.AppWriter => AcceptImpl(server, new WriterForApplication()),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
