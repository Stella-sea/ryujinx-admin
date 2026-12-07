using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Ns.Detail
{
    interface IServiceGetterInterface : IServiceObject
    {
        public NsResult GetReadOnlyApplicationControlDataInterface(out IReadOnlyApplicationControlDataInterface applicationControlDataInterface);
        public NsResult GetApplicationManagerInterface(out IApplicationManagerInterface applicationManagerInterface);
    }
}
