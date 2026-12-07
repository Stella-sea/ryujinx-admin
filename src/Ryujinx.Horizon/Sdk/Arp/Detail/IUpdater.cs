using Ryujinx.Horizon.Sdk.Arp.Types;

namespace Ryujinx.Horizon.Sdk.Arp.Detail
{
    public interface IUpdater
    {
        public ArpResult Issue();
        public ArpResult SetApplicationProcessProperty(ulong pid, ApplicationProcessProperty applicationProcessProperty);
        public ArpResult DeleteApplicationProcessProperty();
        public ArpResult SetApplicationCertificate(ApplicationCertificate applicationCertificate);
    }
}
