using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Sm.Types;
using Ryujinx.Horizon.Services.Jpegdec.Ipc;

namespace Ryujinx.Horizon.Services.Jpegdec
{
    sealed class JpegdecIpcServer : IpcServer
    {
        private const int MaxSessionsCount = 10;

        private const int PointerBufferSize = 0;
        private const int MaxDomains = 10;
        private const int MaxDomainObjects = 0;
        private const int MaxPortsCount = 1;

        private static readonly ManagerOptions _managerOptions = new(PointerBufferSize, MaxDomains, MaxDomainObjects, false);
        
        private ServerManager _serverManager;

        protected override void Initialize()
        {
            Horizon.CurrentThread.HostThread.Name = "{Jpegdec JpegdecServer}";
            
            _serverManager = new ServerManager(Allocator, Sm, MaxPortsCount, _managerOptions, MaxSessionsCount);

            _serverManager.RegisterObjectForServer(new DecoderControlService(), ServiceName.Encode("caps:dc"), MaxSessionsCount);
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
