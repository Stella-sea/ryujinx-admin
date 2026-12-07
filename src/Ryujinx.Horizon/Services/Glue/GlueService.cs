using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Pl;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Glue.Arp;
using Ryujinx.Horizon.Services.Glue.Bgtc;
using Ryujinx.Horizon.Services.Glue.Ectx;
using Ryujinx.Horizon.Services.Glue.Notification;
using Ryujinx.Horizon.Services.Glue.Pl;
using Ryujinx.Horizon.Services.Glue.Time;
using Ryujinx.Horizon.Services.Hid;
using System;

namespace Ryujinx.Horizon.Services.Glue
{
    public sealed class GlueService : ServiceBase, IService, IDisposable
    {
        public const int FontSize = 0x1100000;
        const ulong FontPaOffset = HidService.HidSize;
        
        public static int ServiceCount => 6;

        private static ArpIpcServer _arpServer;
        private static BgtcIpcServer _bgtcServer;
        private static EctxIpcServer _ectxServer;
        private static NotificationIpcServer _notificationServer;
        private static PlIpcServer _plServer;
        private static TimeIpcServer _timeServer;

        public static SharedFontManager SharedFontManager;

        protected override void Run()
        {
            ulong fontPa = Device.Current.System.MemoryManager.MemoryRegions[(int)MemoryRegion.NvServices].Address + FontPaOffset;
            SharedFontManager = new SharedFontManager(fontPa);
            
            _arpServer = IpcServer.Create<ArpIpcServer>(this);
            _bgtcServer = IpcServer.Create<BgtcIpcServer>(this);
            _ectxServer = IpcServer.Create<EctxIpcServer>(this);
            _notificationServer = IpcServer.Create<NotificationIpcServer>(this);
            _plServer = IpcServer.Create<PlIpcServer>(this);
            _timeServer = IpcServer.Create<TimeIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _arpServer.Stop();
            _bgtcServer.Stop();
            _ectxServer.Stop();
            _notificationServer.Stop();
            _plServer.Stop();
            _timeServer.Stop();
        }

        public void Dispose()
        {
            SharedFontManager = null;
        }
    }
}
