using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Omm.Idle;
using Ryujinx.Horizon.Services.Omm.Omm;
using Ryujinx.Horizon.Services.Omm.Ommdisp;
using Ryujinx.Horizon.Services.Omm.Spsm;
using System;

namespace Ryujinx.Horizon.Services.Omm
{
    sealed class OmmService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 4;

        private static IdleIpcServer _idleServer;
        private static OmmIpcServer _ommServer;
        private static OmmdispIpcServer _ommdispServer;
        private static SpsmIpcServer _spsmServer;
        
        public static SystemEventType DisplayResolutionChangeEvent;
        private static KWritableEvent _displayResolutionChangeWritableEvent;
        
        protected override void Run()
        {
            Os.CreateSystemEvent(out DisplayResolutionChangeEvent, EventClearMode.ManualClear, interProcess: true);
            int handle = Os.GetWritableHandleOfSystemEvent(ref DisplayResolutionChangeEvent);
            _displayResolutionChangeWritableEvent = Horizon.GetCurrentProcess().HandleTable.GetObject<KWritableEvent>(handle);
            
            _idleServer = IpcServer.Create<IdleIpcServer>(this);
            _ommServer = IpcServer.Create<OmmIpcServer>(this);
            _ommdispServer = IpcServer.Create<OmmdispIpcServer>(this);
            _spsmServer = IpcServer.Create<SpsmIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _idleServer.Stop();
            _ommServer.Stop();
            _ommdispServer.Stop();
            _spsmServer.Stop();
        }
        
        public static void SignalDisplayResolutionChange()
        {
            _displayResolutionChangeWritableEvent.Signal();
        }

        public void Dispose()
        {
            Os.DestroySystemEvent(ref DisplayResolutionChangeEvent);
        }
    }
}
