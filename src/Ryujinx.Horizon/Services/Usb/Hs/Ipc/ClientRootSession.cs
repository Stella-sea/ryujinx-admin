using Ryujinx.Horizon.Sdk.Usb.Hs;

namespace Ryujinx.Horizon.Services.Usb.Hs.Ipc
{
    partial class ClientRootSession : IClientRootSession
    {
        private bool _isSystemClient;

        public ClientRootSession(bool isSystemClient)
        {
            _isSystemClient = isSystemClient;
        }
    }
}
