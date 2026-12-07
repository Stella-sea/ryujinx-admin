using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Glue;
using Ryujinx.Horizon.Services.Hid.Hid;
using Ryujinx.Horizon.Services.Hid.Hidbus;
using Ryujinx.Horizon.Services.Hid.Irsensor;
using Ryujinx.Horizon.Services.Hid.Xcd;
using System;

namespace Ryujinx.Horizon.Services.Hid
{
    public sealed class HidService : ServiceBase, IService, IDisposable
    {
        public const int HidSize = 0x40000;
        public const int IrSensorSize = 0x8000;
        const ulong IrPaOffset = HidSize + GlueService.FontSize;
        
        public static int ServiceCount => 3;
        
        public static HidImpl HidImpl { get; private set; }
        public static IrSensorImpl IrSensorImpl { get; private set; }
        
        public static KProcess HidProcess { get; private set; }
        
        private static HidIpcServer _hidServer;
        private static HidbusIpcServer _hidbusServer;
        private static XcdIpcServer _xcdServer;
        
        protected override void Run()
        {
            HidProcess = Horizon.GetCurrentProcess();
            
            ulong hidPa = Device.Current.System.MemoryManager.MemoryRegions[(int)MemoryRegion.NvServices].Address;
            HidImpl = new HidImpl(hidPa);
            
            ulong irPa = Device.Current.System.MemoryManager.MemoryRegions[(int)MemoryRegion.NvServices].Address + IrPaOffset;
            IrSensorImpl = new IrSensorImpl(irPa);

            _hidServer = IpcServer.Create<HidIpcServer>(this);
            _hidbusServer = IpcServer.Create<HidbusIpcServer>(this);
            _xcdServer = IpcServer.Create<XcdIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _hidServer.Stop();
            _hidbusServer.Stop();
            _xcdServer.Stop();
        }

        public void Dispose()
        {
            HidProcess = null;
            HidImpl.Dispose();
            HidImpl = null;
            IrSensorImpl = null;
        }
    }
}
