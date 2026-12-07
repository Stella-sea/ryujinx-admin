using LibHac.Common;
using LibHac.Ns;
using Ryujinx.Audio.Backends.CompatLayer;
using Ryujinx.Audio.Integration;
using Ryujinx.Common.Configuration;
using Ryujinx.Cpu;
using Ryujinx.Graphics.GAL;
using Ryujinx.Graphics.Gpu;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Apm;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Services.AppletManager;
using Ryujinx.Horizon.Services.Omm;
using Ryujinx.Memory;
using System;

namespace Ryujinx.Horizon.Common
{
    public abstract class Device : IDisposable
    {
        public static Device Current { get; private set; }
        public Horizon System { get; set; }
        public DeviceConfig Config { get; protected init; }
        
        public abstract int CpuCoresCount { get; }
        
        public GpuContext Gpu { get; }
        
        public IHardwareDeviceDriver AudioDeviceDriver { get; }

        public MemoryBlock Memory { get; }
        
        public PerformanceState PerformanceState { get; private set; }
        public IDebugger Debugger { get; }
        public VirtualFileSystem FileSystem { get; }
        public IUIHandler UIHandler { get; }
        public PerformanceStatistics Statistics { get; }
        
        public bool TurboMode { get; protected set; }
        public bool EnableInternetAccess { get; set; }
        public Action RefreshInputConfig { get; set; }
        
        
        public bool IsPaused { get; private set; }
        
        public long TickScalar
        {
            get => TickSource.TickScalar;
            set => TickSource.TickScalar = value;
        }

        public abstract bool LoadNca(string ncaFile, BlitStruct<ApplicationControlProperty>? customNacpData = null);

        protected Device(
            DeviceConfig config,
            IDebugger debugger,
            VirtualFileSystem fileSystem,
            IRenderer renderer,
            IUIHandler uiHandler,
            IHardwareDeviceDriver audioDeviceDriver)
        {
            Current = this;
            Config = config;
            
            ArgumentNullException.ThrowIfNull(renderer);
            ArgumentNullException.ThrowIfNull(audioDeviceDriver);
            ArgumentNullException.ThrowIfNull(AmService.UserChannelPersistence);
            
#pragma warning disable IDE0055 // Disable formatting
            PerformanceState     = new PerformanceState();
            Debugger             = debugger;
            FileSystem           = fileSystem;
            Gpu                  = new GpuContext(renderer, config.DirtyHacks);
            UIHandler            = uiHandler;
            Statistics           = new PerformanceStatistics();
            AudioDeviceDriver    = new CompatLayerHardwareDeviceDriver(audioDeviceDriver);
            EnableInternetAccess = config.EnableInternetAccess;
#pragma warning restore IDE0055
            
            MemoryAllocationFlags memoryAllocationFlags = config.MemoryManagerMode == MemoryManagerMode.SoftwarePageTable
                ? MemoryAllocationFlags.Reserve
                : MemoryAllocationFlags.Reserve | MemoryAllocationFlags.Mirrorable;
            
            Memory = new MemoryBlock(config.MemoryConfiguration.DramSize, memoryAllocationFlags);
        }
        
        internal static void CommitMemory(ulong address, ulong size)
        {
            ulong alignment = MemoryBlock.GetPageSize();
            ulong endAddress = address + size;

            address &= ~(alignment - 1);
            endAddress = (endAddress + (alignment - 1)) & ~(alignment - 1);

            Current.Memory.Commit(address, endAddress - address);
        }
        
        public void SimulateWakeUpMessage()
        {
            AmService.AppletManager.Messages.Enqueue(AppletMessage.Resume);
            AmService.AppletManager.MessageEvent.ReadableEvent.Signal();
        }
        
        public void ChangeDockedModeState(bool newState)
        {
            if (newState != System.State.DockedMode)
            {
                System.State.DockedMode = newState;
                PerformanceState.PerformanceMode = System.State.DockedMode ? PerformanceMode.Boost : PerformanceMode.Default;

                AmService.AppletManager.Messages.Enqueue(AppletMessage.OperationModeChanged);
                AmService.AppletManager.Messages.Enqueue(AppletMessage.PerformanceModeChanged);
                AmService.AppletManager.MessageEvent.ReadableEvent.Signal();

                OmmService.SignalDisplayResolutionChange();

                RefreshInputConfig?.Invoke();
            }
        }

        public void ProcessFrame()
        {
            Gpu.ProcessShaderCacheQueue();
            Gpu.Renderer.PreFrame();
            Gpu.GPFifo.DispatchCalls();
        }

        public void ToggleTurbo()
        {
            TurboMode = !TurboMode;
            TickScalar = TurboMode ? System.Config.TickScalar : TickSource.RealityTickScalar;
        }
        
        public void TogglePauseEmulation(bool pause)
        {
            lock (System.Processes)
            {
                foreach (KProcess process in System.Processes.Values)
                {
                    if (process.IsApplication)
                    {
                        // Only game process should be paused.
                        process.SetActivity(pause);
                    }
                }

                if (pause && !IsPaused)
                {
                    AudioDeviceDriver.GetPauseEvent().Reset();
                    TickSource.Suspend();
                }
                else if (!pause && IsPaused)
                {
                    AudioDeviceDriver.GetPauseEvent().Set();
                    TickSource.Resume();
                }
            }

            IsPaused = pause;
        }
        
        public void SetVolume(float volume) => AudioDeviceDriver.Volume = Math.Clamp(volume, 0f, 1f);
        public float GetVolume() => AudioDeviceDriver.Volume;
        public bool IsAudioMuted() => AudioDeviceDriver.Volume == 0;
        
        public bool WaitFifo() => Gpu.GPFifo.WaitForCommands();
        public bool ConsumeFrameAvailable() => Gpu.Window.ConsumeFrameAvailable();
        public void PresentFrame(Action swapBuffersCallback) => Gpu.Window.Present(swapBuffersCallback);
        public void DisposeGpu() => Gpu.Dispose();
        
        public void Dispose()
        {
            GC.SuppressFinalize(this);
            Dispose(true);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                System.Dispose();
                
                AudioDeviceDriver.Dispose();
                FileSystem.Dispose();
                
                Memory.Dispose();
                Debugger?.Dispose();
                
                Current = null;
            }
        }
    }
}
