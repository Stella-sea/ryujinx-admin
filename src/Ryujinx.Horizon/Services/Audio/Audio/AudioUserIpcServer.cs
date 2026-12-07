using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Audio.Audio.Ipc;

namespace Ryujinx.Horizon.Services.Audio.Audio
{
    sealed class AudioUserIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 30;

        private const int PointerBufferSize = 0xB40;
        private const int MaxDomains = 30;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _options = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;
        private AudioManagers _managers;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Audio UserServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _options, MaxSessionsCount);
            _managers = new AudioManagers(Device.Current.AudioDeviceDriver);

#pragma warning disable IDE0055 // Disable formatting
            _serverManager.RegisterObjectForServer(new AudioRendererManager(_managers), ServiceName.Encode("audren:u"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new AudioOutManager(_managers), ServiceName.Encode("audout:u"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new AudioInManager(_managers), ServiceName.Encode("audin:u"), MaxSessionsCount);
            _serverManager.RegisterObjectForServer(new FinalOutputRecorderManager(), ServiceName.Encode("audrec:u"), MaxSessionsCount);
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
            _managers.Dispose();
        }
    }
}
