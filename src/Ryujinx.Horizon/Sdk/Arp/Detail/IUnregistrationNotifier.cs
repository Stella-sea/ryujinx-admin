namespace Ryujinx.Horizon.Sdk.Arp.Detail
{
    public interface IUnregistrationNotifier
    {
        public ArpResult GetReadableHandle(out int readableHandle);
    }
}
