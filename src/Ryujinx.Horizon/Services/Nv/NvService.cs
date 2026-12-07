using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel;
using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Nv
{
    sealed class NvService : ServiceBase, IService
    {
        public static int ServiceCount => 2;
        
        private static NvIpcServer _nvServer;
        private static NvDbgIpcServer _nvDbgServer;

        public static readonly IdDictionary DeviceFileIdRegistry = new();

        protected override void Run()
        {
            _nvServer = IpcServer.Create<NvIpcServer>(this);
            _nvDbgServer = IpcServer.Create<NvDbgIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _nvServer.Stop();
            _nvDbgServer.Stop();
            
            NvHostChannelDeviceFile.Destroy();

            foreach (object entry in DeviceFileIdRegistry.Values)
            {
                NvDeviceFile deviceFile = (NvDeviceFile)entry;

                deviceFile.Close();
            }

            DeviceFileIdRegistry.Clear();
        }
    }
}
