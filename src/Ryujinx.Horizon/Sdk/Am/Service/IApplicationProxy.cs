using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IApplicationProxy : IServiceObject
    {
        public AmResult GetCommonStateGetter(out ICommonStateGetter commonStateGetter);
        public AmResult GetSelfController(out ISelfController selfController);
        public AmResult GetWindowController(out IWindowController windowController);
        public AmResult GetAudioController(out IAudioController audioController);
        public AmResult GetDisplayController(out IDisplayController displayController);
        public AmResult GetLibraryAppletCreator(out ILibraryAppletCreator libraryAppletCreator);
        public AmResult GetApplicationFunctions(out IApplicationFunctions applicationFunctions);
        public AmResult GetDebugFunctions(out IDebugFunctions debugFunctions);
    }
}
