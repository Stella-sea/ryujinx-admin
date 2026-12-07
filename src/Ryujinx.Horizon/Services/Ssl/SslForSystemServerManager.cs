using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm;
using Ryujinx.Horizon.Sdk.Ssl;
using Ryujinx.Horizon.Services.Ssl.Ipc;
using System;

namespace Ryujinx.Horizon.Services.Ssl
{
    class SslForSystemServerManager : ServerManager
    {
        public SslForSystemServerManager(HeapAllocator allocator, SmApi sm, int maxPorts, ManagerOptions options, int maxSessions) : base(allocator, sm, maxPorts, options, maxSessions) { }

        protected override Result OnNeedsToAccept(int portIndex, Server server)
        {
            return (SslPortIndex)portIndex switch
            {
                SslPortIndex.System => AcceptImpl(server, new SslServiceForSystem()),
                _ => throw new ArgumentOutOfRangeException(nameof(portIndex)),
            };
        }
    }
}
