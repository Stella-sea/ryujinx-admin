using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Ldn.Detail
{
    interface IClientProcessMonitor : IServiceObject
    {
        public LdnResult RegisterClient(ulong pid, ulong pidPlaceholder);
    }
}
