using Ryujinx.Horizon.Sdk.Ldn.Types;
using Ryujinx.Horizon.Sdk.Settings.Factory;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Ldn.Detail
{
    interface IUserLocalCommunicationService : IServiceObject
    {
        public LdnResult GetState(out NetworkState state);
        public LdnResult GetNetworkInfo(Span<NetworkInfo> networkInfo);
        public LdnResult GetIpv4Address(out uint ip, out uint subnetMask);
        public LdnResult GetDisconnectReason(out DisconnectReason disconnectReason);
        public LdnResult GetSecurityParameter(out SecurityParameter securityParameter);
        public LdnResult GetNetworkConfig(out NetworkConfig networkConfig);
        public LdnResult AttachStateChangeEvent(out int handle);
        public LdnResult GetNetworkInfoAndHistory(Span<NetworkInfo> networkInfo, Span<NodeLatestUpdate> history);
        public LdnResult Scan(
            ushort channel, 
            in ScanFilter scanFilter, 
            out short count, 
            Span<NetworkInfo> networkInfo);
        
        public LdnResult ScanPrivate(
            ushort channel, 
            in ScanFilter scanFilter, 
            out short count,
            Span<NetworkInfo> networkInfo);

        public LdnResult SetWirelessControllerRestriction(uint wirelessControllerRestriction);
        public LdnResult SetProtocol(uint protocolValue);
        public LdnResult OpenAccessPoint();
        public LdnResult CloseAccessPoint();
        public LdnResult CreateNetwork(
            SecurityConfig securityConfig, 
            UserConfig userConfig,
            NetworkConfig networkConfig);
        
        public LdnResult CreateNetworkPrivate(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            NetworkConfig networkConfig,
            Span<AddressEntry> addressEntries);
        
        public LdnResult DestroyNetwork();
        public LdnResult Reject(uint nodeId);
        public LdnResult SetAdvertiseData(Span<byte> advertiseData);
        public LdnResult SetStationAcceptPolicy(AcceptPolicy acceptPolicy);
        public LdnResult AddAcceptFilterEntry(MacAddress macAddress);
        public LdnResult ClearAcceptFilter();
        public LdnResult OpenStation();
        public LdnResult CloseStation();

        public LdnResult Connect(
            Span<NetworkInfo> networkInfo,
            SecurityConfig securityConfig,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint connectionOption);

        public LdnResult ConnectPrivate(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint connectionOption,
            NetworkConfig networkConfig);
        
        public LdnResult Disconnect();
        public LdnResult Initialize(ulong pid, ulong pidPlaceholder);
        public LdnResult FinalizeState(); // Finalize is a reserved function name in C#
        public LdnResult InitializeWithVersion(int version, ulong pid, ulong pidPlaceholder);
    }
}
