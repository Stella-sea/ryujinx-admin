using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Nifm.Detail
{
    interface IStaticService : IServiceObject
    {
        public NifmResult CreateGeneralServiceOld(out IGeneralService service);
        public NifmResult CreateGeneralService(ulong pid, ulong pidPlaceholder, out IGeneralService service);
    }
}
