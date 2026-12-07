using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nifm.Detail
{
    interface IStaticService : IServiceObject
    {
        public NifmResult CreateGeneralService(ulong pid, ulong pidPlaceholder, out IGeneralService service);
    }
}
