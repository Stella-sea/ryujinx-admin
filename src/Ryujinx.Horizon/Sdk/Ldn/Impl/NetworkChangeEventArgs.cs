using Ryujinx.Horizon.Sdk.Ldn.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Ldn.Impl
{
    class NetworkChangeEventArgs : EventArgs
    {
        public NetworkInfo Info;
        public bool Connected;
        public DisconnectReason DisconnectReason;

        public NetworkChangeEventArgs(NetworkInfo info, bool connected, DisconnectReason disconnectReason = DisconnectReason.None)
        {
            Info = info;
            Connected = connected;
            DisconnectReason = disconnectReason;
        }

        public DisconnectReason DisconnectReasonOrDefault(DisconnectReason defaultReason)
        {
            return DisconnectReason == DisconnectReason.None ? defaultReason : DisconnectReason;
        }
    }
}
