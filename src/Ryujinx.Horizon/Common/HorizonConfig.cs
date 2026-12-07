using Ryujinx.Common.Configuration;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Common
{
    /// <remarks>These may be changed after <see cref="Horizon"/> instantiation.</remarks>
    public class HorizonConfig
    {
        /// <summary>
        /// If this is set to true, when a missing service is encountered, it will try to automatically handle it instead of throwing an exception.
        /// </summary>
        public bool IgnoreMissingServices { get; set; }
        
        /// <summary>
        /// If <see cref="IgnoreMissingServices"/> is disabled controls if invalid commands should throw an exception or return <see cref="CmifResult.UnknownCommandId"/>
        /// Always true
        /// </summary>
        public bool ThrowOnInvalidCommandIds { get; }
        
        /// <summary>
        /// Suspend execution when starting an application
        /// </summary>
        public bool DebuggerSuspendOnStart { get; set; }
        
        /// <summary>
        /// Multiplayer LAN Interface ID (device GUID)
        /// </summary>
        public string MultiplayerLanInterfaceId { get; set; }
        
        /// <summary>
        /// Multiplayer Passphrase
        /// </summary>
        public string MultiplayerLdnPassphrase { get; set; }
        
        /// <summary>
        /// Disable P2P mode
        /// </summary>
        public bool MultiplayerDisableP2P { get; set; }
        
        /// <summary>
        /// Aspect Ratio applied to the renderer window by the SurfaceFlinger service.
        /// </summary>
        public AspectRatio AspectRatio { get; set; }
        
        /// <summary>
        /// The initial state of the present interval in the SurfaceFlinger service (previously Vsync).
        /// </summary>
        public VSyncMode VSyncMode { get; }
        
        /// <summary>
        /// The initial state of the custom VSync interval, if enabled and active.
        /// </summary>
        public int CustomVSyncInterval { get; }
        
        /// <summary>
        /// Control the arbitrary scalar applied to emulated CPU tick timing.
        /// </summary>
        public long TickScalar { get; set; }
        
        /// <summary>
        /// The audio volume level.
        /// </summary>
        public float AudioVolume { get; set; }

        public HorizonConfig(
            bool ignoreMissingServices,
            bool debuggerSuspendOnStart,
            string multiplayerLanInterfaceId,
            string multiplayerLdnPassphrase,
            bool multiplayerDisableP2P,
            AspectRatio aspectRatio,
            VSyncMode vSyncMode,
            int customVSyncInterval,
            long tickScalar,
            float audioVolume)
        {
            IgnoreMissingServices = ignoreMissingServices;
            ThrowOnInvalidCommandIds = true;
            DebuggerSuspendOnStart = debuggerSuspendOnStart;
            MultiplayerLanInterfaceId = multiplayerLanInterfaceId;
            MultiplayerLdnPassphrase = multiplayerLdnPassphrase;
            MultiplayerDisableP2P = multiplayerDisableP2P;
            AspectRatio = aspectRatio;
            VSyncMode = vSyncMode;
            CustomVSyncInterval = customVSyncInterval;
            TickScalar = tickScalar;
            AudioVolume = audioVolume;
        }
    }
}
