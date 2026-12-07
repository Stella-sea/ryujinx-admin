using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Display.Caps;
using Ryujinx.Horizon.Services.Display.Cec;
using Ryujinx.Horizon.Services.Display.Lbl;
using Ryujinx.Horizon.Services.Display.Mmnv;
using Ryujinx.Horizon.Services.Display.Vi;
using System;

namespace Ryujinx.Horizon.Services.Display
{
    public sealed class DisplayService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 6;

        private static MmnvIpcServer _mmnvServer;
        private static ScreenShotIpcServer _screenShotServer;
        private static ScreenShotControlIpcServer _screenShotControlServer;
        private static LblIpcServer _lblServer;
        private static CecIpcServer _cecServer;
        private static ViIpcServer _viServer;
        
        private static SystemEventType _vsyncEvent;
        private static KProcess _process;
        private static int _eventHandle;
        
        protected override void Run()
        {
            _process = Horizon.GetCurrentProcess();
            
            Os.CreateSystemEvent(out _vsyncEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
            
            _mmnvServer = IpcServer.Create<MmnvIpcServer>(this);
            _screenShotServer = IpcServer.Create<ScreenShotIpcServer>(this);
            _screenShotControlServer = IpcServer.Create<ScreenShotControlIpcServer>(this);
            _lblServer = IpcServer.Create<LblIpcServer>(this);
            _cecServer = IpcServer.Create<CecIpcServer>(this);
            _viServer = IpcServer.Create<ViIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _mmnvServer.Stop();
            _screenShotServer.Stop();
            _screenShotControlServer.Stop();
            _lblServer.Stop();
            _cecServer.Stop();
            _viServer.Stop();
        }
        
        public static void SignalVsync()
        {
            if (_process is null)
            {
                return; // The Display Service isn't running, so we can't signal the event
            }
            
            KWritableEvent writableEvent = _process.HandleTable.GetObject<KWritableEvent>(Os.GetWritableHandleOfSystemEvent(ref _vsyncEvent));

            if (writableEvent != null)
            {
                writableEvent.Signal();
            }
            else
            {
                KernelResult.InvalidHandle.AbortOnFailure();
            }
        }
        
        public static int GetVsyncEventHandle()
        {
            // replace with Os.GetReadableHandleOfSystemEvent(ref _vsyncEvent); when VI is ported
            if (_eventHandle == 0)
            {
                int handle = Os.GetReadableHandleOfSystemEvent(ref _vsyncEvent);

                KReadableEvent readableEvent = _process.HandleTable.GetObject<KReadableEvent>(handle);
            
                Horizon.GetCurrentProcess().HandleTable.GenerateHandle(readableEvent, out _eventHandle);
            }
            
            return _eventHandle;
        }

        public void Dispose()
        {
            Os.DestroySystemEvent(ref _vsyncEvent);
            _eventHandle = 0;
            _process = null;
        }
    }
}
