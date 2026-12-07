using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Arp.Detail
{
    public interface IReader
    {
        public ArpResult GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, ulong applicationInstanceId);
        public ArpResult GetApplicationControlProperty(out ApplicationControlProperty applicationControlProperty, ulong applicationInstanceId);
        public ArpResult GetApplicationProcessProperty(out ApplicationProcessProperty applicationControlProperty, ulong applicationInstanceId);
        public ArpResult GetApplicationInstanceId(out ulong applicationInstanceId, ulong pid);
        public ArpResult GetApplicationInstanceUnregistrationNotifier(out IUnregistrationNotifier unregistrationNotifier);
        public ArpResult ListApplicationInstanceId(out int count, Span<ulong> applicationInstanceIdList);
        public ArpResult GetMicroApplicationInstanceId(out ulong MicroApplicationInstanceId, ulong pid);
        public ArpResult GetApplicationCertificate(out ApplicationCertificate applicationCertificate, ulong applicationInstanceId);
    }
}
