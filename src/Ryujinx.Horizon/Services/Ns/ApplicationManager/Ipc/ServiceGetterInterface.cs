using Ryujinx.Horizon.Sdk.Ns;
using Ryujinx.Horizon.Sdk.Ns.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ns.ApplicationManager.Ipc
{
    partial class ServiceGetterInterface : IServiceGetterInterface
    {
        [CmifCommand(7989)]
        // GetReadOnlyApplicationControlDataInterface() -> object<nn::ns::detail::IReadOnlyApplicationControlDataInterface>
        public NsResult GetReadOnlyApplicationControlDataInterface(out IReadOnlyApplicationControlDataInterface applicationControlDataInterface)
        {
            applicationControlDataInterface = new ReadOnlyApplicationControlDataInterface();

            return NsResult.Success;
        }
        
        [CmifCommand(7996)]
        // GetApplicationManagerInterface() -> object<nn::ns::detail::IApplicationManagerInterface>
        public NsResult GetApplicationManagerInterface(out IApplicationManagerInterface applicationManagerInterface)
        {
            applicationManagerInterface = new ApplicationManagerInterface();

            return NsResult.Success;
        }
    }
}
