namespace Ryujinx.Horizon.Sdk.Arp.Detail
{
    public interface IWriter
    {
        public ArpResult AcquireRegistrar(out IRegistrar registrar);
        public ArpResult UnregisterApplicationInstance(ulong applicationInstanceId);
        public ArpResult AcquireApplicationProcessPropertyUpdater(out IUpdater updater, ulong applicationInstanceId);
        public ArpResult AcquireApplicationCertificateUpdater(out IUpdater updater, ulong applicationInstanceId);
    }
}
