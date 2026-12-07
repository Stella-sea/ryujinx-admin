using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Pctl.Detail.Ipc
{
    interface IParentalControlServiceFactory : IServiceObject
    {
        public PctlResult CreateService(ulong pid, ulong pidReserved, out IParentalControlService service);
        public PctlResult CreateServiceWithoutInitialize(ulong pid, ulong pidReserved, out IParentalControlService service);
    }
}
