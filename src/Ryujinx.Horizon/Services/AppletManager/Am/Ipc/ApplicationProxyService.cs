using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    // [Service("appletOE")]
    partial class ApplicationProxyService : IApplicationProxyService
    {
        [CmifCommand(0)]
        // OpenApplicationProxy(u64, pid, handle<copy>) -> object<nn::am::service::IApplicationProxy>
        public AmResult OpenApplicationProxy(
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
