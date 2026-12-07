using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Pm.Detail
{
    interface IInformationInterface : IServiceObject
    {
        public PmResult GetProgramId(ulong pid, out ulong titleId);
    }
}
