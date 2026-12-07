using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface ISystemAppletProxy : IServiceObject
    {
        public AmResult GetCommonStateGetter(out ICommonStateGetter commonStateGetter);
        public AmResult GetSelfController(out ISelfController selfController);
        public AmResult GetWindowController(out IWindowController windowController);
        public AmResult GetAudioController(out IAudioController audioController);
        public AmResult GetDisplayController(out IDisplayController displayController);
        public AmResult GetLibraryAppletCreator(out ILibraryAppletCreator libraryAppletCreator);
        public AmResult GetHomeMenuFunctions(out IHomeMenuFunctions homeMenuFunctions);
        public AmResult GetGlobalStateController(out IGlobalStateController globalStateController);
        public AmResult GetApplicationCreator(out IApplicationCreator applicationCreator);
        public AmResult GetAppletCommonFunctions(out IAppletCommonFunctions appletCommonFunctions);
        public AmResult GetDebugFunctions(out IDebugFunctions debugFunctions);
    }
}
