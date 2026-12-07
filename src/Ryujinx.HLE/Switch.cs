using LibHac.Common;
using LibHac.Fs.Shim;
using LibHac.Ns;
using Ryujinx.Audio.Integration;
using Ryujinx.Common;
using Ryujinx.Common.Configuration;
using Ryujinx.Cpu;
using Ryujinx.Graphics.GAL;
using Ryujinx.HLE.Debugger;
using Ryujinx.HLE.HOS;
using Ryujinx.HLE.HOS.Applets;
using Ryujinx.HLE.Loaders.Processes;
using Ryujinx.HLE.UI;
using Ryujinx.Horizon;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Apm.Types;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Services.AppletManager;
using Ryujinx.Horizon.Services.ProcessManager;
using System;

namespace Ryujinx.HLE
{
    public sealed class Switch : Device
    {
        public static new Switch Current => (Switch)Device.Current;

        public ProcessLoader Processes { get; }
        public TamperMachine TamperMachine { get; }
        public new IHostUIHandler UIHandler => (IHostUIHandler)Device.Current.UIHandler;

        public override int CpuCoresCount => 4; // Switch has a quad-core Tegra X1 SoC

        public Switch(
            DeviceConfig deviceConfig, 
            HorizonConfig horizonConfig,
            VirtualFileSystem fileSystem,
            IRenderer renderer,
            IHostUIHandler uiHandler,
            IHardwareDeviceDriver audioDeviceDriver,
            Action<string> crashEmulation = null) : base(
            deviceConfig,
            deviceConfig.EnableGdbStub ? new Debugger.Debugger(deviceConfig.GdbStubPort) : null,
            fileSystem,
            renderer,
            uiHandler,
            audioDeviceDriver)
        {
            // Assign System first, as some System Init code needs it assigned
            System = new Horizon.Horizon(
                horizonConfig,
                new HorizonFsClient(),
                () => (new HleProcessDebugger()), 
                () => (new DebuggerInterface()),
                crashEmulation);

#pragma warning disable IDE0055 // Disable formatting
            AmService.AppletCreator = new AppletCreator();
            Processes               = new ProcessLoader();
            TamperMachine           = new TamperMachine();
#pragma warning restore IDE0055

            System.InitializeServices();
            
            System.State.SetLanguage(Config.SystemLanguage);
            System.State.SetRegion(Config.SystemRegion);
            System.GlobalAccessLogMode = Config.FsGlobalAccessLogMode;
            System.State.DockedMode = Config.EnableDockedMode;
            
            TickScalar = TurboMode ? System.Config.TickScalar : TickSource.RealityTickScalar;
            PerformanceState.PerformanceMode = System.State.DockedMode ? PerformanceMode.Boost : PerformanceMode.Default;
        }

        public bool LoadCart(string exeFsDir, string romFsFile = null) => Processes.LoadUnpackedNca(exeFsDir, romFsFile);
        public bool LoadXci(string xciFile, ulong applicationId = 0) => Processes.LoadXci(xciFile, applicationId);
        public override bool LoadNca(string ncaFile, BlitStruct<ApplicationControlProperty>? customNacpData = null) => Processes.LoadNca(ncaFile, customNacpData);
        public bool LoadNsp(string nspFile, ulong applicationId = 0) => Processes.LoadNsp(nspFile, applicationId);
        public bool LoadProgram(string fileName) => Processes.LoadNxo(fileName);

        public void EnableCheats() => ModLoader.EnableCheats(Processes.ActiveApplication.ProgramId, TamperMachine);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (LibHacHorizonManager.ApplicationClient != null)
                {
                    ProcessManagerService.PmClient.Fs.UnregisterProgram(LibHacHorizonManager.ApplicationClient.Os.GetCurrentProcessId().Value).ThrowIfFailure();
                }
            }
            
            base.Dispose(disposing);
            
            if (disposing)
            {
                Processes.ClearAllProcesses();

                TitleIDs.CurrentApplication.Value = null;
            }
        }
    }
}
