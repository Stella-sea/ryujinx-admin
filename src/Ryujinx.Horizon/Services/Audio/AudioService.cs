using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Audio.Audio;
using Ryujinx.Horizon.Services.Audio.codec;

namespace Ryujinx.Horizon.Services.Audio
{
    sealed class AudioService : ServiceBase, IService
    {
        public static int ServiceCount => 4;

        private static AudioAppletIpcServer _audioAppletServer;
        private static AudioDebugIpcServer _audioDebugServer;
        private static AudioUserIpcServer _audioUserServer;
        private static HwopusIpcServer _hwopusServer;
        
        protected override void Run()
        {
            _audioAppletServer = IpcServer.Create<AudioAppletIpcServer>(this);
            _audioDebugServer = IpcServer.Create<AudioDebugIpcServer>(this);
            _audioUserServer = IpcServer.Create<AudioUserIpcServer>(this);
            _hwopusServer = IpcServer.Create<HwopusIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _audioAppletServer.Stop();
            _audioDebugServer.Stop();
            _audioUserServer.Stop();
            _hwopusServer.Stop();
        }
    }
}
