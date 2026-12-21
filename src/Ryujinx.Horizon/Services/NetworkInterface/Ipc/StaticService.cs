using Ryujinx.Horizon.Sdk.Nifm;
using Ryujinx.Horizon.Sdk.Nifm.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.NetworkInterface.Ipc
{
    partial class StaticService : IStaticService
    {
        [CmifCommand(4)]
        // CreateGeneralService() -> object<nn::nifm::detail::IGeneralService>
        public NifmResult CreateGeneralServiceOld(out IGeneralService service)
        {
            service = new GeneralService();

            return NifmResult.Success;
        }
        
        [CmifCommand(5)] // 3.0.0+
        // CreateGeneralService(u64, pid) -> object<nn::nifm::detail::IGeneralService>
        public NifmResult CreateGeneralService([ClientProcessId] ulong pid, ulong pidPlaceholder, out IGeneralService service)
        {
            service = new GeneralService();

            return NifmResult.Success;
        }
    }
}
