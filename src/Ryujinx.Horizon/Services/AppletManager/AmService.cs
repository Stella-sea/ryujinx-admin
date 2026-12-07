using LibHac;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.AppletManager.Caps;
using Ryujinx.Horizon.Services.Glue;
using Ryujinx.Horizon.Services.Hid;
using Ryujinx.Horizon.Services.Psc;
using System;

namespace Ryujinx.Horizon.Services.AppletManager
{
    public sealed class AmService : ServiceBase, IService, IDisposable
    {
        public const int AppletCaptureBufferSize = 0x384000;
        
        public static int ServiceCount => 2;

        private static AmIpcServer _amServer;
        private static CapsIpcServer _capsServer;
        
        public static AppletManager AppletManager { get; private set; }
        public static IAppletCreator AppletCreator { get; set; }
        public static HorizonClient AmClient { get; set; }
        public static UserChannelPersistence UserChannelPersistence { get; set; }
        
        protected override void Run()
        {
            ulong appletCaptureBufferPa = Device.Current.System.MemoryManager.MemoryRegions[(int)MemoryRegion.NvServices].Address + HidService.HidSize + GlueService.FontSize + HidService.IrSensorSize + PscService.TimeSize;
            AppletManager = new AppletManager(appletCaptureBufferPa);

            AppletManager.SetFocus(true);
            
            _amServer = IpcServer.Create<AmIpcServer>(this);
            _capsServer = IpcServer.Create<CapsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _amServer.Stop();
            _capsServer.Stop();
        }

        public void Dispose()
        {
            AppletManager = null;
        }
    }
}
