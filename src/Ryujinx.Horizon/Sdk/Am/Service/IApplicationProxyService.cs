using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IApplicationProxyService : IServiceObject
    {
        public AmResult OpenApplicationProxy(ulong pid, ulong pidPlaceholder, int handle, out IApplicationProxy applicationProxy);
    }
}
