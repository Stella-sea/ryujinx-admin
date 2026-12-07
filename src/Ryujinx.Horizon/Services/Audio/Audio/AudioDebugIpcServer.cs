using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Audio.Audio.Ipc;

namespace Ryujinx.Horizon.Services.Audio.Audio
{
    sealed class AudioDebugIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 6;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 6;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Audio DebugServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            
#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new AudioSnoopManager(),             ServiceName.Encode("auddev"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new AudioSystemManagerForDebugger(), ServiceName.Encode("aud:d"),  MaxSessionsCount);
#pragma warning restore IDE0055
        }

        protected override void ServiceRequests()
        {
            _serverManager.ServiceRequests();
        }
        
        public override void Stop()
        {
            _serverManager.RequestStopProcessing();
        }

        protected override void Close()
        {
            _serverManager.Dispose();
        }
    }
}
