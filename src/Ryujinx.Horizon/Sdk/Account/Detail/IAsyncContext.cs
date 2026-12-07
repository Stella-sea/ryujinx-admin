using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Account.Detail
{
    interface IAsyncContext : IServiceObject
    {
        public AccountResult GetSystemEvent(out int eventHandle);
        public AccountResult Cancel();
        public AccountResult HasDone(out bool hasDone);
        public AccountResult GetResult();
    }
}
