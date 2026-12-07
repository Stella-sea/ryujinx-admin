using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class AudioController : IAudioController
    {
        [CmifCommand(0)]
        // SetExpectedMasterVolume(f32, f32)
        public AmResult SetExpectedMasterVolume(float appletVolume, float libraryAppletVolume)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(1)]
        // GetMainAppletExpectedMasterVolume() -> f32
        public AmResult GetMainAppletExpectedMasterVolume(out float appletVolume)
        {
            appletVolume = 1f;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(2)]
        // GetLibraryAppletExpectedMasterVolume() -> f32
        public AmResult GetLibraryAppletExpectedMasterVolume(out float libraryAppletVolume)
        {
            libraryAppletVolume = 1f;

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(3)]
        // ChangeMainAppletMasterVolume(f32, u64)
        public AmResult ChangeMainAppletMasterVolume(float unknown0, ulong unknown1)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }

        [CmifCommand(4)]
        // SetTransparentVolumeRate(f32)
        public AmResult SetTransparentVolumeRate(float unknown0)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return AmResult.Success;
        }
    }
}
