using Ryujinx.Common.Logging;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Ldn.Types;
using Ryujinx.Horizon.Services.Ldn.Ldn.Ipc;
using System;

namespace Ryujinx.Horizon.Sdk.Ldn.Impl
{
    class Station : IDisposable
    {
        public NetworkInfo NetworkInfo;
        public Array8<NodeLatestUpdate> LatestUpdates = new();

        private readonly UserLocalCommunicationService _parent;

        public bool Connected { get; private set; }

        public ProxyConfig Config => _parent.NetworkClient.Config;

        public Station(UserLocalCommunicationService parent)
        {
            _parent = parent;

            _parent.NetworkClient.NetworkChange += NetworkChanged;
        }

        private void NetworkChanged(object sender, NetworkChangeEventArgs e)
        {
            LatestUpdates.CalculateLatestUpdate(NetworkInfo.Ldn.Nodes, e.Info.Ldn.Nodes);

            NetworkInfo = e.Info;

            if (Connected != e.Connected)
            {
                Connected = e.Connected;

                if (Connected)
                {
                    _parent.SetState(NetworkState.StationConnected);
                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,$"NetworkChanged: {NetworkInfo}");
                }
                else
                {
                    _parent.SetDisconnectReason(e.DisconnectReasonOrDefault(DisconnectReason.DestroyedByUser));
                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,"NetworkChanged: Disconnected (DestroyedByUser)");
                }
            }
            else
            {
                _parent.SetState();
            }
        }

        public void Dispose()
        {
            if (_parent.NetworkClient != null)
            {
                _parent.NetworkClient.DisconnectNetwork();

                _parent.NetworkClient.NetworkChange -= NetworkChanged;
            }
        }

        private LdnResult NetworkErrorToResult(NetworkError error)
        {
            return error switch
            {
                NetworkError.None => LdnResult.Success,
                NetworkError.VersionTooLow => LdnResult.VersionTooLow,
                NetworkError.VersionTooHigh => LdnResult.VersionTooHigh,
                NetworkError.TooManyPlayers => LdnResult.TooManyPlayers,

                NetworkError.ConnectFailure => LdnResult.ConnectFailure,
                NetworkError.ConnectNotFound => LdnResult.ConnectNotFound,
                NetworkError.ConnectTimeout => LdnResult.ConnectTimeout,
                NetworkError.ConnectRejected => LdnResult.ConnectRejected,

                _ => LdnResult.DeviceNotAvailable,
            };
        }

        public LdnResult Connect(
            SecurityConfig securityConfig,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint optionUnknown,
            NetworkInfo networkInfo)
        {
            ConnectRequest request = new()
            {
                SecurityConfig = securityConfig,
                UserConfig = userConfig,
                LocalCommunicationVersion = localCommunicationVersion,
                OptionUnknown = optionUnknown,
                NetworkInfo = networkInfo,
            };

            return NetworkErrorToResult(_parent.NetworkClient.Connect(request));
        }

        public LdnResult ConnectPrivate(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint optionUnknown,
            NetworkConfig networkConfig)
        {
            ConnectPrivateRequest request = new()
            {
                SecurityConfig = securityConfig,
                SecurityParameter = securityParameter,
                UserConfig = userConfig,
                LocalCommunicationVersion = localCommunicationVersion,
                OptionUnknown = optionUnknown,
                NetworkConfig = networkConfig,
            };

            return NetworkErrorToResult(_parent.NetworkClient.ConnectPrivate(request));
        }
    }
}
