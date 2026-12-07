namespace Ryujinx.Horizon.Services
{
    public class KernelServiceBase : ServiceBase
    {
        protected override void SignalReady()
        {
            ServiceTable.SignalKernelServiceReady();
        }
    }
}
