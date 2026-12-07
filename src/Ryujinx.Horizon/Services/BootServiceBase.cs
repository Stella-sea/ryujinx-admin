namespace Ryujinx.Horizon.Services
{
    public class BootServiceBase : ServiceBase
    {
        protected override void SignalReady()
        {
            ServiceTable.SignalBootServiceReady();
        }
    }
}
