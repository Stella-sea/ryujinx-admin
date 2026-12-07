using Ryujinx.Horizon.Sdk.Pctl;
using Ryujinx.Horizon.Sdk.Pctl.Detail.Ipc;
using Ryujinx.Horizon.Sdk.Sf;
using IParentalControlService = Ryujinx.Horizon.Sdk.Pctl.Detail.Ipc.IParentalControlService;

namespace Ryujinx.Horizon.Services.Pctl.Ipc
{
    partial class ParentalControlServiceFactory : IParentalControlServiceFactory
    {
        private readonly int _permissionFlag;

        public ParentalControlServiceFactory( int permissionFlag)
        {
            _permissionFlag = permissionFlag;
        }

        [CmifCommand(0)]
        // CreateService(u64, pid) -> object<nn::pctl::detail::ipc::IParentalControlService>
        public PctlResult CreateService([ClientProcessId] ulong pid, ulong pidReserved, out IParentalControlService service)
        {
            service = new ParentalControlService(pid, true, _permissionFlag);

            return PctlResult.Success;
        }

        [CmifCommand(1)] // 4.0.0+
        // CreateServiceWithoutInitialize(u64, pid) -> object<nn::pctl::detail::ipc::IParentalControlService>
        public PctlResult CreateServiceWithoutInitialize([ClientProcessId] ulong pid, ulong pidReserved, out IParentalControlService service)
        {
            service = new ParentalControlService(pid, false, _permissionFlag);

            return PctlResult.Success;
        }
    }
}
