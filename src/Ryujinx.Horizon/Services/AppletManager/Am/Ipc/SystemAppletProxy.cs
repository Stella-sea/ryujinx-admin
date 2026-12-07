using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class SystemAppletProxy : ISystemAppletProxy
    {
        private readonly ulong _pid;

        public SystemAppletProxy(ulong pid)
        {
            _pid = pid;
        }

        [CmifCommand(0)]
        // GetCommonStateGetter() -> object<nn::am::service::ICommonStateGetter>
        public AmResult GetCommonStateGetter(out ICommonStateGetter commonStateGetter)
        {
            commonStateGetter = new CommonStateGetter();

            return AmResult.Success;
        }

        [CmifCommand(1)]
        // GetSelfController() -> object<nn::am::service::ISelfController>
        public AmResult GetSelfController(out ISelfController selfController)
        {
            selfController = new SelfController(_pid);

            return AmResult.Success;
        }

        [CmifCommand(2)]
        // GetWindowController() -> object<nn::am::service::IWindowController>
        public AmResult GetWindowController(out IWindowController windowController)
        {
            windowController = new WindowController(_pid);

            return AmResult.Success;
        }

        [CmifCommand(3)]
        // GetAudioController() -> object<nn::am::service::IAudioController>
        public AmResult GetAudioController(out IAudioController audioController)
        {
            audioController = new AudioController();

            return AmResult.Success;
        }

        [CmifCommand(4)]
        // GetDisplayController() -> object<nn::am::service::IDisplayController>
        public AmResult GetDisplayController(out IDisplayController displayController)
        {
            displayController = new DisplayController();

            return AmResult.Success;
        }

        [CmifCommand(11)]
        // GetLibraryAppletCreator() -> object<nn::am::service::ILibraryAppletCreator>
        public AmResult GetLibraryAppletCreator(out ILibraryAppletCreator libraryAppletCreator)
        {
            libraryAppletCreator = new LibraryAppletCreator();

            return AmResult.Success;
        }

        [CmifCommand(20)]
        // GetHomeMenuFunctions() -> object<nn::am::service::IHomeMenuFunctions>
        public AmResult GetHomeMenuFunctions(out IHomeMenuFunctions homeMenuFunctions)
        {
            homeMenuFunctions = new HomeMenuFunctions();

            return AmResult.Success;
        }

        [CmifCommand(21)]
        // GetGlobalStateController() -> object<nn::am::service::IGlobalStateController>
        public AmResult GetGlobalStateController(out IGlobalStateController globalStateController)
        {
            globalStateController = new GlobalStateController();

            return AmResult.Success;
        }

        [CmifCommand(22)]
        // GetApplicationCreator() -> object<nn::am::service::IApplicationCreator>
        public AmResult GetApplicationCreator(out IApplicationCreator applicationCreator)
        {
            applicationCreator = new ApplicationCreator();

            return AmResult.Success;
        }

        [CmifCommand(23)]
        // GetAppletCommonFunctions() -> object<nn::am::service::IAppletCommonFunctions>
        public AmResult GetAppletCommonFunctions(out IAppletCommonFunctions appletCommonFunctions)
        {
            appletCommonFunctions = new AppletCommonFunctions();

            return AmResult.Success;
        }

        [CmifCommand(1000)]
        // GetDebugFunctions() -> object<nn::am::service::IDebugFunctions>
        public AmResult GetDebugFunctions(out IDebugFunctions debugFunctions)
        {
            debugFunctions = new DebugFunctions();

            return AmResult.Success;
        }
    }
}
