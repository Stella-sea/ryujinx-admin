using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;

namespace Ryujinx.Horizon.Sdk.Arp.Detail
{
    public interface IRegistrar
    {
        public ArpResult Issue(out ulong applicationInstanceId);
        public ArpResult SetApplicationLaunchProperty(ApplicationLaunchProperty applicationLaunchProperty);
        public ArpResult SetApplicationControlProperty(in ApplicationControlProperty applicationControlProperty);
    }
}
