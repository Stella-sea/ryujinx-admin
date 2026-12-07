using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IAudioController : IServiceObject
    {
        public AmResult SetExpectedMasterVolume(float appletVolume, float libraryAppletVolume);
        public AmResult GetMainAppletExpectedMasterVolume(out float appletVolume);
        public AmResult GetLibraryAppletExpectedMasterVolume(out float libraryAppletVolume);
        public AmResult ChangeMainAppletMasterVolume(float unknown0, ulong unknown1);
        public AmResult SetTransparentVolumeRate(float unknown0);
    }
}
