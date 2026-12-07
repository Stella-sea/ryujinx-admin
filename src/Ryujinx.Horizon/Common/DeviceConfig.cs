using LibHac.Tools.FsSystem;
using Ryujinx.Common.Configuration;
using Ryujinx.Common.Configuration.Multiplayer;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Settings.Types;

namespace Ryujinx.Horizon.Common
{
    /// <remarks>This cannot be changed after <see cref="Device"/> instantiation.</remarks>
    public readonly struct DeviceConfig
    {
        /// <summary>
        /// Memory Configuration
        /// </summary>
        public MemoryConfiguration MemoryConfiguration { get; }
        
        /// <summary>
        /// Memory Manager Mode
        /// </summary>
        public MemoryManagerMode MemoryManagerMode { get; }
        
        /// <summary>
        /// Enables Persistent Profiled Translation Cache for the cpu emulator.
        /// </summary>
        public bool EnablePptc { get; }
        
        /// <summary>
        /// Enables gdbstub to allow for debugging of the guest.
        /// </summary>
        public bool EnableGdbStub { get; }
        
        /// <summary>
        /// A TCP port to use to expose a gdbstub for a debugger to connect to.
        /// </summary>
        public ushort GdbStubPort { get; }
        
        /// <summary>
        /// Use Hypervisor over JIT if available.
        /// </summary>
        public bool UseHypervisor { get; }
        
        /// <summary>
        /// Control LibHac's integrity check level.
        /// </summary>
        public IntegrityCheckLevel FsIntegrityCheckLevel { get; }
        
        /// <summary>
        /// The initial internet access state.
        /// </summary>
        public bool EnableInternetAccess { get; }
        
        /// <summary>
        /// Multiplayer Mode
        /// </summary>
        public MultiplayerMode MultiplayerMode { get; }
        
        /// <summary>
        /// LDN Server
        /// </summary>
        public string MultiplayerLdnServer { get; }
        
        /// <summary>
        /// The system timezone used by the time service.
        /// </summary>
        public string TimeZone { get; }
        
        /// <summary>
        /// The system time offset to apply to the time service steady and local clocks.
        /// </summary>
        public long SystemTimeOffset { get; }
        
        /// <summary>
        /// The language used for the system state.
        /// </summary>
        public Language SystemLanguage { get; }
        
        /// <summary>
        /// The region used for the system state.
        /// </summary>
        public RegionCode SystemRegion { get; }
        
        /// <summary>
        /// The initial docked state.
        /// </summary>
        public bool EnableDockedMode { get; }

        /// <summary>
        /// FS Global Access Log Mode
        /// </summary>
        public int FsGlobalAccessLogMode { get; }
        
        /// <summary>
        /// The list of dirty hacks the emulator can use for specific game fixes.
        /// Makung a Dirty Hack is a last resort if a game physically cannot boot due to e.g. cpu instruction timings
        /// </summary>
        public DirtyHacks DirtyHacks { get; }
        
        public DeviceConfig(
            MemoryConfiguration memoryConfiguration,
            MemoryManagerMode memoryManagerMode,
            bool enablePptc,
            bool enableGdbStub,
            ushort gdbStubPort,
            bool useHypervisor,
            IntegrityCheckLevel fsIntegrityCheckLevel,
            bool enableInternetAccess,
            MultiplayerMode multiplayerMode,
            string multiplayerLdnServer,
            string timeZone,
            long systemTimeOffset,
            Language systemLanguage,
            RegionCode systemRegion,
            bool enableDockedMode,
            int fsGlobalAccessLogMode,
            DirtyHacks dirtyHacks)
        {
            MemoryConfiguration = memoryConfiguration;
            MemoryManagerMode = memoryManagerMode;
            EnablePptc = enablePptc;
            EnableGdbStub = enableGdbStub;
            GdbStubPort = gdbStubPort;
            UseHypervisor = useHypervisor;
            FsIntegrityCheckLevel = fsIntegrityCheckLevel;
            EnableInternetAccess = enableInternetAccess;
            MultiplayerMode = multiplayerMode;
            MultiplayerLdnServer = multiplayerLdnServer;
            TimeZone = timeZone;
            SystemTimeOffset = systemTimeOffset;
            SystemLanguage = systemLanguage;
            SystemRegion = systemRegion;
            EnableDockedMode = enableDockedMode;
            FsGlobalAccessLogMode = fsGlobalAccessLogMode;
            DirtyHacks = dirtyHacks;
        }
    }
}
