using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class LibraryAppletAccessor : ILibraryAppletAccessor, IDisposable
    {
        private readonly IApplet _applet;

        private readonly AppletSession _normalSession;
        private readonly AppletSession _interactiveSession;

        private readonly KEvent _stateChangedEvent;
        private readonly KEvent _normalOutDataEvent;
        private readonly KEvent _interactiveOutDataEvent;

        private int _stateChangedEventHandle;
        private int _normalOutDataEventHandle;
        private int _interactiveOutDataEventHandle;

        private int _indirectLayerHandle;

        public LibraryAppletAccessor(AppletId appletId)
        {
            _stateChangedEvent = new KEvent();
            _normalOutDataEvent = new KEvent();
            _interactiveOutDataEvent = new KEvent();

            _applet = AmService.AppletCreator.Create(appletId);

            _normalSession = new AppletSession();
            _interactiveSession = new AppletSession();

            _applet.AppletStateChanged += OnAppletStateChanged;
            _normalSession.DataAvailable += OnNormalOutData;
            _interactiveSession.DataAvailable += OnInteractiveOutData;

            Logger.Info?.Print(LogClass.ServiceAm, $"Applet '{appletId}' created.");
        }

        private void OnAppletStateChanged(object sender, EventArgs e)
        {
            _stateChangedEvent.WritableEvent.Signal();
        }

        private void OnNormalOutData(object sender, EventArgs e)
        {
            _normalOutDataEvent.WritableEvent.Signal();
        }

        private void OnInteractiveOutData(object sender, EventArgs e)
        {
            _interactiveOutDataEvent.WritableEvent.Signal();
        }

        [CmifCommand(0)]
        // GetAppletStateChangedEvent() -> handle<copy>
        public AmResult GetAppletStateChangedEvent([CopyHandle] out int eventHandle)
        {
            if (_stateChangedEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_stateChangedEvent.ReadableEvent, out _stateChangedEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _stateChangedEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(10)]
        // Start()
        public AmResult Start()
        {
            return (AmResult)_applet.Start(_normalSession.GetConsumer(), _interactiveSession.GetConsumer());
        }

        [CmifCommand(20)]
        // RequestExit()
        public AmResult RequestExit()
        {
            // TODO: Since we don't support software Applet for now, we can just signals the changed state of the applet.
            _stateChangedEvent.ReadableEvent.Signal();

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(30)]
        // GetResult()
        public AmResult GetResult()
        {
            return (AmResult)_applet.GetResult();
        }

        [CmifCommand(60)]
        // PresetLibraryAppletGpuTimeSliceZero()
        public AmResult PresetLibraryAppletGpuTimeSliceZero()
        {
            // NOTE: This call reset two internal fields to 0 and one internal field to "true".
            //       It seems to be used only with software keyboard inline.
            //       Since we don't support applets for now, it's fine to stub it.

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }
        
        [CmifCommand(90)]
        // Unknown90(ulong[4])
        public AmResult Unknown90(ulong unknown0, ulong unknown1, ulong unknown2, ulong unknown3)
        {
            // NOTE: This call is performed on SDK 20+ when applet is called.
            //       Since we don't support most applets for now, it's fine to stub it.
            //       Throw if values are not 0 to learn more about what this function does.

            if (unknown0 != 0 || unknown1 != 0 ||
                unknown2 != 0 || unknown3 != 0)
            {
                throw new NotImplementedException();
            }

            Logger.Stub?.PrintStub(LogClass.ServiceAm);
            return AmResult.Success;
        }

        [CmifCommand(100)]
        // PushInData(object<nn::am::service::IStorage>)
        public AmResult PushInData(IStorage storage)
        {
            _normalSession.Push(storage.Data);

            return AmResult.Success;
        }

        [CmifCommand(101)]
        // PopOutData() -> object<nn::am::service::IStorage>
        public AmResult PopOutData(out IStorage storage)
        {
            storage = null;
            
            if (_normalSession.TryPop(out byte[] data))
            {
                storage = new Storage(data);

                _normalOutDataEvent.WritableEvent.Clear();

                return AmResult.Success;
            }

            return AmResult.NotAvailable;
        }

        [CmifCommand(103)]
        // PushInteractiveInData(object<nn::am::service::IStorage>)
        public AmResult PushInteractiveInData(IStorage storage)
        {
            _interactiveSession.Push(storage.Data);

            return AmResult.Success;
        }

        [CmifCommand(104)]
        // PopInteractiveOutData() -> object<nn::am::service::IStorage>
        public AmResult PopInteractiveOutData(out IStorage storage)
        {
            storage = null;
            
            if (_interactiveSession.TryPop(out byte[] data))
            {
                storage = new Storage(data);

                _interactiveOutDataEvent.WritableEvent.Clear();

                return AmResult.Success;
            }

            return AmResult.NotAvailable;
        }

        [CmifCommand(105)]
        // GetPopOutDataEvent() -> handle<copy>
        public AmResult GetPopOutDataEvent([CopyHandle] out int eventHandle)
        {
            if (_normalOutDataEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_normalOutDataEvent.ReadableEvent, out _normalOutDataEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _normalOutDataEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(106)]
        // GetPopInteractiveOutDataEvent() -> handle<copy>
        public AmResult GetPopInteractiveOutDataEvent([CopyHandle] out int eventHandle)
        {
            if (_interactiveOutDataEventHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(_interactiveOutDataEvent.ReadableEvent, out _interactiveOutDataEventHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            eventHandle = _interactiveOutDataEventHandle;

            return AmResult.Success;
        }

        [CmifCommand(110)]
        // NeedsToExitProcess()
        public AmResult NeedsToExitProcess(out bool needsToExit)
        {
            needsToExit = false;
            
            return AmResult.Stubbed;
        }

        [CmifCommand(150)]
        // RequestForAppletToGetForeground()
        public AmResult RequestForAppletToGetForeground(out ulong unknown)
        {
            unknown = 0;
            
            return AmResult.Stubbed;
        }

        [CmifCommand(160)] // 2.0.0+
        // GetIndirectLayerConsumerHandle() -> u64 indirect_layer_consumer_handle
        public AmResult GetIndirectLayerConsumerHandle([ClientProcessId] ulong pid, ulong pidPlaceholder, [CopyHandle] out ulong indirectHandle)
        {
            _indirectLayerHandle = AmService.AppletManager.IndirectLayerHandles.Add(_applet);

            indirectHandle = (ulong)_indirectLayerHandle;

            return AmResult.Success;
        }

        public void Dispose()
        {
            if (_stateChangedEventHandle != 0)
            {
                Syscall.CloseHandle(_stateChangedEventHandle);
            }

            if (_normalOutDataEventHandle != 0)
            {
                Syscall.CloseHandle(_normalOutDataEventHandle);
            }

            if (_interactiveOutDataEventHandle != 0)
            {
                Syscall.CloseHandle(_interactiveOutDataEventHandle);
            }

            AmService.AppletManager.IndirectLayerHandles.Delete(_indirectLayerHandle);
        }
    }
}
