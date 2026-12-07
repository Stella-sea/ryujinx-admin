using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    // [Service("appletAE")]
    partial class AllSystemAppletProxiesService : IAllSystemAppletProxiesService
    {
        [CmifCommand(100)]
        // OpenSystemAppletProxy(u64, pid, handle<copy>) -> object<nn::am::service::ISystemAppletProxy>
        public AmResult OpenSystemAppletProxy(
            [ClientProcessId] ulong pid, 
            ulong pidPlaceholder, 
            [CopyHandle] int handle,
            out ISystemAppletProxy systemAppletProxy)
        {
            systemAppletProxy = new SystemAppletProxy(pid);

            return AmResult.Success;
        }

        [CmifCommand(200)]
        [CmifCommand(201)] // 3.0.0+
        // OpenLibraryAppletProxy(u64, pid, handle<copy>) -> object<nn::am::service::ILibraryAppletProxy>
        public AmResult OpenLibraryAppletProxy(
            [ClientProcessId] ulong pid, 
            ulong pidPlaceholder, 
            [CopyHandle] int handle,
            out ILibraryAppletProxy libraryAppletProxy)
        {
            libraryAppletProxy = new LibraryAppletProxy(pid);

            return AmResult.Success;
        }

        [CmifCommand(350)]
        // OpenSystemApplicationProxy(u64, pid, handle<copy>) -> object<nn::am::service::IApplicationProxy>
        public AmResult OpenSystemApplicationProxy(
            [ClientProcessId] ulong pid, 
            ulong pidPlaceholder, 
            [CopyHandle] int handle,
            out IApplicationProxy applicationProxy)
        {
            applicationProxy = new ApplicationProxy(pid, handle);

            return AmResult.Success;
        }
    }
}
