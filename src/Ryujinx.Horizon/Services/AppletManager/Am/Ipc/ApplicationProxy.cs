using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class ApplicationProxy : IApplicationProxy
    {
        private readonly ulong _pid;
        private readonly int _applicationHandle;
        public ApplicationProxy(ulong pid, int handle)
        {
            _pid = pid;
            _applicationHandle = handle;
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
        // GetApplicationFunctions() -> object<nn::am::service::IApplicationFunctions>
        public AmResult GetApplicationFunctions(out IApplicationFunctions applicationFunctions)
        {
            applicationFunctions = new ApplicationFunctions(_pid);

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
