using Ryujinx.Common;
using Ryujinx.Common.Configuration.Multiplayer;
using Ryujinx.Common.Logging;
using Ryujinx.Common.Memory;
using Ryujinx.Common.Utilities;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Ldn.Detail;
using Ryujinx.Horizon.Sdk.Ldn.Impl;
using Ryujinx.Horizon.Sdk.Ldn.LdnMitm;
using Ryujinx.Horizon.Sdk.Ldn.LdnRyu;
using Ryujinx.Horizon.Sdk.Ldn.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Settings.Factory;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Net;
using System.Net.NetworkInformation;

namespace Ryujinx.Horizon.Services.Ldn.Ldn.Ipc
{
    partial class UserLocalCommunicationService : IUserLocalCommunicationService, IDisposable
    {
        public INetworkClient NetworkClient { get; private set; }
        
        private const int NifmRequestID = 90;
        private const string DefaultIPAddress = "127.0.0.1";
        private const string DefaultSubnetMask = "255.255.255.0";
        private const bool IsDevelopment = false;

        private SystemEventType _stateChangeEvent;

        private NetworkState _state;
        private DisconnectReason _disconnectReason;
        private LdnResult _nifmResultCode;

        private AccessPoint _accessPoint;
        private Station _station;

        private ulong _pid;

        public UserLocalCommunicationService()
        {
            Os.CreateSystemEvent(out _stateChangeEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
            _state = NetworkState.None;
            _disconnectReason = DisconnectReason.None;
        }

        private ushort CheckDevelopmentChannel(ushort channel)
        {
            return (ushort)(!IsDevelopment ? 0 : channel);
        }

        private SecurityMode CheckDevelopmentSecurityMode(SecurityMode securityMode)
        {
            return !IsDevelopment ? SecurityMode.Retail : securityMode;
        }

        private bool CheckLocalCommunicationIdPermission(ulong localCommunicationIdChecked)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty controlProperty, applicationInstanceId);

            foreach (ulong localCommunicationId in controlProperty.LocalCommunicationId.AsSpan())
            {
                if (localCommunicationId == localCommunicationIdChecked)
                {
                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,"CheckLocalCommumicationIdPermission: Checked!");
                    return true;
                }
            }
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,"CheckLocalCommumicationIdPermission: Check failed!");
            return false;
        }

        [CmifCommand(0)]
        // GetState() -> s32 state
        public LdnResult GetState(out NetworkState state)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                state = NetworkState.Error;
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,$"GetState: _nifmResultCode = {((Result)_nifmResultCode).ToPrintableResult()}");
                return LdnResult.Success;
            }

            // NOTE: Returns LdnResult.InvalidArgument if _state is null, doesn't occur in our case.
            state = _state;

            return LdnResult.Success;
        }

        public void SetState()
        {
            Horizon.CurrentProcessBackup = LdnService.LdnProcess;
            
            Os.SignalSystemEvent(ref _stateChangeEvent);
        }

        public void SetState(NetworkState state)
        {
            _state = state;

            SetState();
        }

        [CmifCommand(1)]
        // GetNetworkInfo() -> buffer<network_info<0x480>, 0x1a>
        public LdnResult GetNetworkInfo([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x480)] Span<NetworkInfo> networkInfo)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,$"GetNetworkInfo: _nifmResultCode = {((Result)_nifmResultCode).ToPrintableResult()}");
                return _nifmResultCode;
            }

            LdnResult resultCode = GetNetworkInfoImpl(out networkInfo[0]);
            if (resultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,$"GetState: resultCode = {((Result)resultCode).ToPrintableResult()}");
                return resultCode;
            }

            return LdnResult.Success;
        }

        private LdnResult GetNetworkInfoImpl(out NetworkInfo networkInfo)
        {
            if (_state == NetworkState.StationConnected)
            {
                networkInfo = _station.NetworkInfo;
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,"GetNetworkInfoImpl: _station");
            }
            else if (_state == NetworkState.AccessPointCreated)
            {
                networkInfo = _accessPoint.NetworkInfo;
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,"GetNetworkInfoImpl: _accessPoint");
            }
            else
            {
                networkInfo = new NetworkInfo();
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,"GetNetworkInfoImpl: Invalid state!");
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,$"GetNetworkInfoImpl: networkInfo = {networkInfo}");
                return LdnResult.InvalidState;
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn,$"GetNetworkInfoImpl: networkInfo = {networkInfo}");
            return LdnResult.Success;
        }

        private NodeLatestUpdate[] GetNodeLatestUpdateImpl(int count)
        {
            if (_state == NetworkState.StationConnected)
            {
                return _station.LatestUpdates.ConsumeLatestUpdate(count);
            }
            else if (_state == NetworkState.AccessPointCreated)
            {
                return _accessPoint.LatestUpdates.ConsumeLatestUpdate(count);
            }
            else
            {
                return [];
            }
        }

        [CmifCommand(2)]
        // GetIpv4Address() -> (u32 ip_address, u32 subnet_mask)
        public LdnResult GetIpv4Address(out uint ip, out uint subnetMask)
        {
            ip = 0;
            subnetMask = 0;
            
            if (_nifmResultCode != LdnResult.Success)
            {
                return _nifmResultCode;
            }

            // NOTE: Return LdnResult.InvalidArgument if ip_address and subnet_mask are null, doesn't occur in our case.

            if (_state is NetworkState.AccessPointCreated or NetworkState.StationConnected)
            {
                ProxyConfig config = _state switch
                {
                    NetworkState.AccessPointCreated => _accessPoint.Config,
                    NetworkState.StationConnected => _station.Config,

                    _ => default
                };

                if (config.ProxyIp == 0)
                {
                    (_, UnicastIPAddressInformation unicastAddress) = NetworkHelpers.GetLocalInterface(Device.Current.System.Config.MultiplayerLanInterfaceId);

                    if (unicastAddress == null)
                    {
                        ip = NetworkHelpers.ConvertIpv4Address(DefaultIPAddress);
                        subnetMask = NetworkHelpers.ConvertIpv4Address(DefaultSubnetMask);
                    }
                    else
                    {
                        Logger.NetLog?.Print(LogClass.ServiceLdn, $"Console's LDN IP is \"{unicastAddress.Address}\".");

                        ip = NetworkHelpers.ConvertIpv4Address(unicastAddress.Address);
                        subnetMask = NetworkHelpers.ConvertIpv4Address(unicastAddress.IPv4Mask);
                    }
                }
                else
                {
                    Logger.NetLog?.Print(LogClass.ServiceLdn, $"LDN obtained proxy IP.");

                    ip = config.ProxyIp;
                    subnetMask = config.ProxySubnetMask;
                }
            }
            else
            {
                return LdnResult.InvalidArgument;
            }

            return LdnResult.Success;
        }

        [CmifCommand(3)]
        // GetDisconnectReason() -> u16 disconnect_reason
        public LdnResult GetDisconnectReason(out DisconnectReason disconnectReason)
        {
            // NOTE: Returns LdnResult.InvalidArgument if _disconnectReason is null, doesn't occur in our case.

            disconnectReason = _disconnectReason;
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetDisconnectReason: {_disconnectReason}");
            return LdnResult.Success;
        }

        public void SetDisconnectReason(DisconnectReason reason)
        {
            if (_state != NetworkState.Initialized)
            {
                _disconnectReason = reason;

                SetState(NetworkState.Initialized);
            }
        }

        [CmifCommand(4)]
        // GetSecurityParameter() -> bytes<0x20, 1> security_parameter
        public LdnResult GetSecurityParameter(out SecurityParameter securityParameter)
        {
            securityParameter = default;
            
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetSecurityParameter: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            LdnResult resultCode = GetNetworkInfoImpl(out NetworkInfo networkInfo);
            if (resultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetSecurityParameter: resultCode = {resultCode}");
                return resultCode;
            }

            securityParameter = new()
            {
                Data = new Array16<byte>(),
                SessionId = networkInfo.NetworkId.SessionId,
            };
            
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetSecurityParameter: securityParameter = {securityParameter}");
            return LdnResult.Success;
        }

        [CmifCommand(5)]
        // GetNetworkConfig() -> bytes<0x20, 8> network_config
        public LdnResult GetNetworkConfig(out NetworkConfig networkConfig)
        {
            networkConfig = default;;
            
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetNetworkConfig: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            LdnResult resultCode = GetNetworkInfoImpl(out NetworkInfo networkInfo);
            if (resultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetNetworkConfig: resultCode = {resultCode}");
                return resultCode;
            }

            networkConfig = new()
            {
                IntentId = networkInfo.NetworkId.IntentId,
                Channel = networkInfo.Common.Channel,
                NodeCountMax = networkInfo.Ldn.NodeCountMax,
                LocalCommunicationVersion = networkInfo.Ldn.Nodes[0].LocalCommunicationVersion,
                Reserved2 = new Array10<byte>(),
            };
            
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetNetworkConfig: networkConfig = {networkConfig}");

            return LdnResult.Success;
        }

        [CmifCommand(100)]
        // AttachStateChangeEvent() -> handle<copy>
        public LdnResult AttachStateChangeEvent([CopyHandle] out int handle)
        {
            handle = Os.GetReadableHandleOfSystemEvent(ref _stateChangeEvent);

            // Returns LdnResult.InvalidArgument if handle is null, doesn't occur in our case since we already throw an Exception.

            return LdnResult.Success;
        }

        [CmifCommand(101)]
        // GetNetworkInfoAndHistory() -> (buffer<network_info<0x480>, 0x1a>, buffer<node_latest_update, 0xa>)
        public LdnResult GetNetworkInfoAndHistory(
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x480)] Span<NetworkInfo> networkInfo, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<NodeLatestUpdate> history)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetNetworkInfoLatestUpdate: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            LdnResult resultCode = GetNetworkInfoImpl(out networkInfo[0]);
            if (resultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"GetNetworkInfoLatestUpdate: resultCode = {resultCode}");
                return resultCode;
            }

            GetNodeLatestUpdateImpl(8).AsSpan().CopyTo(history);

            return LdnResult.Success;
        }

        [CmifCommand(102)]
        // Scan(u16 channel, bytes<0x60, 8> scan_filter) -> (u16 count, buffer<network_info, 0x22>)
        public LdnResult Scan(
            ushort channel, 
            in ScanFilter scanFilter, 
            out short count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<NetworkInfo> networkInfo)
        {
            return ScanImpl(channel, scanFilter, out count, networkInfo);
        }

        [CmifCommand(103)]
        // ScanPrivate(u16 channel, bytes<0x60, 8> scan_filter) -> (u16 count, buffer<network_info, 0x22>)
        public LdnResult ScanPrivate(
            ushort channel, 
            in ScanFilter scanFilter, 
            out short count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<NetworkInfo> networkInfo)
        {
            return ScanImpl(channel, scanFilter, out count, networkInfo, true);
        }

        private LdnResult ScanImpl(ushort channel, ScanFilter scanFilter, out short count, Span<NetworkInfo> networkInfo, bool isPrivate = false)
        {
            count = 0;
            
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ScanImpl: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (!isPrivate)
            {
                channel = CheckDevelopmentChannel(channel);
            }

            LdnResult resultCode = LdnResult.InvalidArgument;

            if (networkInfo.Length != 0)
            {
                ScanFilterFlag scanFilterFlag = scanFilter.Flag;

                    if (!scanFilterFlag.HasFlag(ScanFilterFlag.NetworkType) || scanFilter.NetworkType <= NetworkType.All)
                    {
                        if (scanFilterFlag.HasFlag(ScanFilterFlag.Ssid))
                        {
                            if (scanFilter.Ssid.Length <= 31)
                            {
                                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ScanImpl: resultCode = {resultCode}");
                                return resultCode;
                            }
                        }

                        if (!scanFilterFlag.HasFlag(ScanFilterFlag.MacAddress))
                        {
                            if (scanFilterFlag > ScanFilterFlag.All)
                            {
                                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ScanImpl: resultCode = {resultCode}");
                                return resultCode;
                            }

                            if (_state - 3 >= NetworkState.AccessPoint)
                            {
                                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "ScanImpl: Invalid state!");
                                resultCode = LdnResult.InvalidState;
                            }
                            else
                            {
                                if (scanFilter.NetworkId.IntentId.LocalCommunicationId == -1 && NetworkClient.NeedsRealId)
                                {
                                    using ArpApi arp = new();
                                    arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
                                    arp.GetApplicationControlProperty(out ApplicationControlProperty controlProperty, applicationInstanceId);

                                    scanFilter.NetworkId.IntentId.LocalCommunicationId = (long)controlProperty.LocalCommunicationId[0];
                                }

                                resultCode = ScanInternal(networkInfo, channel, scanFilter, out int counter);

                                count = (short)counter;
                            }
                        }
                        else
                        {
                            throw new NotSupportedException();
                        }
                    }
            }
            
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ScanImpl: resultCode = {resultCode}");
            return resultCode;
        }

        private LdnResult ScanInternal(Span<NetworkInfo> buffer, ushort channel, ScanFilter scanFilter, out int counter)
        {
            int maxGames = buffer.Length;
            
            NetworkInfo[] availableGames = NetworkClient.Scan(channel, scanFilter);

            counter = 0;

            foreach (NetworkInfo networkInfo in availableGames)
            {
                buffer[counter] = networkInfo;

                if (++counter >= maxGames)
                {
                    break;
                }
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ScanInternal: availableGames = {availableGames}");
            return LdnResult.Success;
        }

        [CmifCommand(104)] // 5.0.0+
        // SetWirelessControllerRestriction(u32 wireless_controller_restriction)
        public LdnResult SetWirelessControllerRestriction(uint wirelessControllerRestriction)
        {
            // NOTE: Return LdnResult.InvalidArgument if an internal IPAddress is null, doesn't occur in our case.

            if (wirelessControllerRestriction > 1)
            {
                return LdnResult.InvalidArgument;
            }

            if (_state != NetworkState.Initialized)
            {
                return LdnResult.InvalidState;
            }

            // NOTE: WirelessControllerRestriction value is used for the btm service in SetWlanMode call.
            //       Since we use our own implementation we can do nothing here.

            return LdnResult.Success;
        }

        [CmifCommand(106)] // 20.0.0+
        // SetProtocol(u32)
        public LdnResult SetProtocol(uint protocolValue)
        {
            // On NX only input value 1 or 3 is allowed, with an error being thrown otherwise.

            if (protocolValue != 1 && protocolValue != 3)
            {
                throw new ArgumentException($"{GetType().FullName}: Protocol value is not 1 or 3!! Protocol value: {protocolValue}");
            }
            
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"SetProtocol: protocolValue = {protocolValue}");
            Logger.Stub?.PrintStub(LogClass.ServiceLdn, new { protocolValue});
            return LdnResult.Success;
        }

        [CmifCommand(200)]
        // OpenAccessPoint()
        public LdnResult OpenAccessPoint()
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"OpenAccessPoint: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (_state != NetworkState.Initialized)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "OpenAccessPoint: Invalid state!");
                return LdnResult.InvalidState;
            }

            CloseStation();

            SetState(NetworkState.AccessPoint);

            _accessPoint = new AccessPoint(this);

            // NOTE: Calls nifm service and return related result codes.
            //       Since we use our own implementation we can return LdnResult.Success.

            return LdnResult.Success;
        }

        [CmifCommand(201)]
        // CloseAccessPoint()
        public LdnResult CloseAccessPoint()
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"CloseAccessPoint: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (_state is NetworkState.AccessPoint or NetworkState.AccessPointCreated)
            {
                DestroyNetworkImpl(DisconnectReason.DestroyedByUser);
            }
            else
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "CloseAccessPoint: Invalid state!");
                return LdnResult.InvalidState;
            }

            SetState(NetworkState.Initialized);

            return LdnResult.Success;
        }

        private void CloseAccessPointImpl()
        {
            _accessPoint?.Dispose();
            _accessPoint = null;
        }

        [CmifCommand(202)]
        // CreateNetwork(bytes<0x44, 2> security_config, bytes<0x30, 1> user_config, bytes<0x20, 8> network_config)
        public LdnResult CreateNetwork(
            SecurityConfig securityConfig, 
            UserConfig userConfig,
            NetworkConfig networkConfig)
        {
            return CreateNetworkImpl(
                securityConfig,
                default,
                userConfig,
                networkConfig, // Alignment issues?
                Span<AddressEntry>.Empty);
        }

        [CmifCommand(203)]
        // CreateNetworkPrivate(bytes<0x44, 2> security_config, bytes<0x20, 1> security_parameter, bytes<0x30, 1>, bytes<0x20, 8> network_config, buffer<unknown, 9> address_entry, int count)
        public LdnResult CreateNetworkPrivate(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            NetworkConfig networkConfig, // Alignment issues?
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer)] Span<AddressEntry> addressEntries)
        {
            return CreateNetworkImpl(
                securityConfig,
                securityParameter,
                userConfig,
                networkConfig,
                addressEntries);
        }

        private LdnResult CreateNetworkImpl(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            NetworkConfig networkConfig,
            Span<AddressEntry> addressEntries)
        {
            if (networkConfig.IntentId.LocalCommunicationId == -1 && NetworkClient.NeedsRealId)
            {
                using ArpApi arp = new();
                arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
                arp.GetApplicationControlProperty(out ApplicationControlProperty controlProperty, applicationInstanceId);

                networkConfig.IntentId.LocalCommunicationId = (long)controlProperty.LocalCommunicationId[0];
            }

            bool isLocalCommunicationIdValid = CheckLocalCommunicationIdPermission((ulong)networkConfig.IntentId.LocalCommunicationId);
            if (!isLocalCommunicationIdValid && NetworkClient.NeedsRealId)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "CreateNetworkImpl: Invalid object!");
                return LdnResult.InvalidObject;
            }

            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"CreateNetworkImpl: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            networkConfig.Channel = CheckDevelopmentChannel(networkConfig.Channel);
            securityConfig.SecurityMode = CheckDevelopmentSecurityMode(securityConfig.SecurityMode);

            if (networkConfig.NodeCountMax <= LdnConst.NodeCountMax)
            {
                if ((((ulong)networkConfig.LocalCommunicationVersion) & 0x80000000) == 0)
                {
                    if (securityConfig.SecurityMode <= SecurityMode.Retail)
                    {
                        if (securityConfig.Passphrase.Length <= LdnConst.PassphraseLengthMax)
                        {
                            if (_state == NetworkState.AccessPoint)
                            {
                                if (addressEntries.Length > 0)
                                {
                                    AddressList addressList = default;
                                    addressEntries.CopyTo(addressList.Addresses.AsSpan());

                                    _accessPoint.CreateNetworkPrivate(securityConfig, securityParameter, userConfig, networkConfig, addressList);
                                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"CreateNetworkImpl: Created private network! " +
                                        $"| securityConfig = {securityConfig} | securityParameter = {securityParameter} " +
                                        $"| userConfig = {userConfig} | networkConfig = {networkConfig} | addressList = {addressList}");
                                }
                                else
                                {
                                    _accessPoint.CreateNetwork(securityConfig, userConfig, networkConfig);
                                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"CreateNetworkImpl: Created network! " +
                                        $"| securityConfig = {securityConfig} | userConfig = {userConfig} | networkConfig = {networkConfig}");
                                }
                                
                                SetState(NetworkState.AccessPointCreated);

                                return LdnResult.Success;
                            }
                            else
                            {
                                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "CreateNetworkImpl: Invalid state!");
                                return LdnResult.InvalidState;
                            }
                        }
                    }
                }
            }

            return LdnResult.InvalidArgument;
        }

        [CmifCommand(204)]
        // DestroyNetwork()
        public LdnResult DestroyNetwork()
        {
            return DestroyNetworkImpl(DisconnectReason.DestroyedByUser);
        }

        private LdnResult DestroyNetworkImpl(DisconnectReason disconnectReason)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"DestroyNetworkImpl: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (disconnectReason - 3 <= DisconnectReason.DisconnectedByUser)
            {
                if (_state == NetworkState.AccessPointCreated)
                {
                    CloseAccessPointImpl();

                    SetState(NetworkState.AccessPoint);

                    return LdnResult.Success;
                }

                CloseAccessPointImpl();

                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "DestroyNetworkImpl: Invalid state!");
                return LdnResult.InvalidState;
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "DestroyNetworkImpl: Invalid argument!");
            return LdnResult.InvalidArgument;
        }

        [CmifCommand(205)]
        // Reject(u32 node_id)
        public LdnResult Reject(uint nodeId)
        {
            return RejectImpl(DisconnectReason.Rejected, nodeId);
        }

        private LdnResult RejectImpl(DisconnectReason disconnectReason, uint nodeId)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"RejectImpl: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (_state != NetworkState.AccessPointCreated)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "RejectImpl: Invalid state!");
                return LdnResult.InvalidState; // Must be network host to reject nodes.
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"RejectImpl: disconnectReason = {disconnectReason} | nodeId = {nodeId}");
            return NetworkClient.Reject(disconnectReason, nodeId);
        }

        [CmifCommand(206)]
        // SetAdvertiseData(buffer<advertise_data, 0x21>)
        public LdnResult SetAdvertiseData([Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> advertiseData)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"SetAdvertiseData: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (advertiseData.Length is 0 or > LdnConst.AdvertiseDataSizeMax)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "SetAdvertiseData: Invalid argument!");
                return LdnResult.InvalidArgument;
            }

            if (_state is NetworkState.AccessPoint or NetworkState.AccessPointCreated)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"SetAdvertiseData: advertiseData = {advertiseData.ToArray()}");
                return _accessPoint.SetAdvertiseData(advertiseData);
            }
            else
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "SetAdvertiseData: Invalid state!");
                return LdnResult.InvalidState;
            }
        }

        [CmifCommand(207)]
        // SetStationAcceptPolicy(u8 accept_policy)
        public LdnResult SetStationAcceptPolicy(AcceptPolicy acceptPolicy)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"SetStationAcceptPolicy: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (acceptPolicy > AcceptPolicy.WhiteList)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "SetStationAcceptPolicy: Invalid argument!");
                return LdnResult.InvalidArgument;
            }

            if (_state is NetworkState.AccessPoint or NetworkState.AccessPointCreated)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"SetStationAcceptPolicy: acceptPolicy = {acceptPolicy}");
                return _accessPoint.SetStationAcceptPolicy(acceptPolicy);
            }
            else
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "SetStationAcceptPolicy: Invalid state!");
                return LdnResult.InvalidState;
            }
        }

        [CmifCommand(208)]
        // AddAcceptFilterEntry(bytes<6, 1> mac_address)
        public LdnResult AddAcceptFilterEntry(MacAddress macAddress)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"AddAcceptFilterEntry: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            // TODO

            return LdnResult.Success;
        }

        [CmifCommand(209)]
        // ClearAcceptFilter()
        public LdnResult ClearAcceptFilter()
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ClearAcceptFilter: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            // TODO

            return LdnResult.Success;
        }

        [CmifCommand(300)]
        // OpenStation()
        public LdnResult OpenStation()
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"OpenStation: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (_state != NetworkState.Initialized)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "OpenStation: Invalid state!");
                return LdnResult.InvalidState;
            }

            CloseAccessPointImpl();

            SetState(NetworkState.Station);

            _station?.Dispose();
            _station = new Station(this);

            // NOTE: Calls nifm service and returns related result codes.
            //       Since we use our own implementation we can return LdnResult.Success.
            
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"OpenStation: _station = {_station}");

            return LdnResult.Success;
        }

        [CmifCommand(301)]
        // CloseStation()
        public LdnResult CloseStation()
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"CloseStation: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (_state is NetworkState.Station or NetworkState.StationConnected)
            {
                DisconnectImpl(DisconnectReason.DisconnectedByUser);
            }
            else
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "CloseStation: Invalid state!");
                return LdnResult.InvalidState;
            }

            SetState(NetworkState.Initialized);
            
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "CloseStation: Closed.");
            return LdnResult.Success;
        }

        private void CloseStationImpl()
        {
            _station?.Dispose();
            _station = null;
        }

        [CmifCommand(302)]
        // Connect(bytes<0x44, 2> security_config, bytes<0x30, 1> user_config, u32 local_communication_version, u32 option_unknown, buffer<network_info<0x480>, 0x19>)
        public LdnResult Connect(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x480)] Span<NetworkInfo> networkInfo,
            SecurityConfig securityConfig,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint connectionOption)
        {
            return ConnectImpl(
                securityConfig,
                default,
                userConfig,
                localCommunicationVersion,
                connectionOption,
                default,
                networkInfo[0]);
        }

        [CmifCommand(303)]
        // ConnectPrivate(bytes<0x44, 2> security_config, bytes<0x20, 1> security_parameter, bytes<0x30, 1> user_config, u32 local_communication_version, u32 option_unknown, bytes<0x20, 8> network_config)
        public LdnResult ConnectPrivate(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint connectionOption,
            NetworkConfig networkConfig) // Alignment issues?
        {
            return ConnectImpl(
                securityConfig, 
                securityParameter, 
                userConfig, 
                localCommunicationVersion, 
                connectionOption, 
                networkConfig,
                default,
                true);
        }

        private LdnResult ConnectImpl(
            SecurityConfig securityConfig,
            SecurityParameter securityParameter,
            UserConfig userConfig,
            uint localCommunicationVersion,
            uint connectionOption,
            NetworkConfig networkConfig,
            NetworkInfo networkInfo,
            bool isPrivate = false)
        {
            if (networkInfo.NetworkId.IntentId.LocalCommunicationId == -1 && NetworkClient.NeedsRealId)
            {
                using ArpApi arp = new();
                arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
                arp.GetApplicationControlProperty(out ApplicationControlProperty controlProperty, applicationInstanceId);

                networkInfo.NetworkId.IntentId.LocalCommunicationId = (long)controlProperty.LocalCommunicationId[0];
            }

            bool isLocalCommunicationIdValid = CheckLocalCommunicationIdPermission((ulong)networkInfo.NetworkId.IntentId.LocalCommunicationId);
            if (!isLocalCommunicationIdValid && NetworkClient.NeedsRealId)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "ConnectImpl: Invalid object!");
                return LdnResult.InvalidObject;
            }

            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ConnectImpl: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            securityConfig.SecurityMode = CheckDevelopmentSecurityMode(securityConfig.SecurityMode);

            LdnResult resultCode = LdnResult.InvalidArgument;

            if (securityConfig.SecurityMode - 1 <= SecurityMode.Debug)
            {
                if (connectionOption <= 1 && (localCommunicationVersion >> 15) == 0 && securityConfig.PassphraseSize <= 64)
                {
                    resultCode = LdnResult.VersionTooLow;
                    if (localCommunicationVersion >= 0)
                    {
                        resultCode = LdnResult.VersionTooHigh;
                        if (localCommunicationVersion <= short.MaxValue)
                        {
                            if (_state != NetworkState.Station)
                            {
                                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "ConnectImpl: Invalid state!");
                                resultCode = LdnResult.InvalidState;
                            }
                            else
                            {
                                if (isPrivate)
                                {
                                    resultCode = _station.ConnectPrivate(securityConfig, securityParameter, userConfig, localCommunicationVersion, connectionOption, networkConfig);
                                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ConnectImpl: Private connection established! " +
                                        $"| securityConfig = {securityConfig} | securityParameter = {securityParameter} | userConfig = {userConfig} " +
                                        $"| localCommunicationVersion = {localCommunicationVersion} | connectionOption = {connectionOption} | networkConfig = {networkConfig}");
                                }
                                else
                                {
                                    resultCode = _station.Connect(securityConfig, userConfig, localCommunicationVersion, connectionOption, networkInfo);
                                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ConnectImpl: Connection established! " +
                                        $"| securityConfig = {securityConfig} | userConfig = {userConfig} " +
                                        $"| localCommunicationVersion = {localCommunicationVersion} | connectionOption = {connectionOption} | networkConfig = {networkConfig}");
                                }
                                
                                SetState(NetworkState.StationConnected);
                            }
                        }
                    }
                }
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"ConnectImpl: resultCode = {resultCode}");

            return resultCode;
        }

        [CmifCommand(304)]
        // Disconnect()
        public LdnResult Disconnect()
        {
            return DisconnectImpl(DisconnectReason.DisconnectedByUser);
        }

        private LdnResult DisconnectImpl(DisconnectReason disconnectReason)
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"DisconnectImpl: _nifmResultCode = {_nifmResultCode}");
                return _nifmResultCode;
            }

            if (disconnectReason <= DisconnectReason.DisconnectedBySystem)
            {
                if (_state == NetworkState.StationConnected)
                {
                    SetState(NetworkState.Station);

                    CloseStationImpl();

                    _disconnectReason = disconnectReason;

                    Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"DisconnectImpl: _disconnectReason = {_disconnectReason}");
                    return LdnResult.Success;
                }

                CloseStationImpl();

                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "DisconnectImpl: Invalid state!");
                return LdnResult.InvalidState;
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "DisconnectImpl: Invalid argument!");
            return LdnResult.InvalidArgument;
        }

        [CmifCommand(400)]
        // Initialize(pid)
        public LdnResult Initialize([ClientProcessId] ulong pid, ulong pidPlaceholder)
        {
            return InitializeImpl(pid, NifmRequestID);
        }

        [CmifCommand(401)]
        // Finalize()
        public LdnResult FinalizeState()
        {
            if (_nifmResultCode != LdnResult.Success)
            {
                Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"Finalize: _disconnectReason = {_disconnectReason}");
                return _nifmResultCode;
            }

            // NOTE: Use true when its called in nn::ldn::detail::ISystemLocalCommunicationService
            LdnResult resultCode = FinalizeImpl(false);
            if (resultCode == LdnResult.Success)
            {
                SetDisconnectReason(DisconnectReason.None);
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"Finalize: resultCode = {resultCode}");
            return resultCode;
        }

        private LdnResult FinalizeImpl(bool isCausedBySystem)
        {
            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, "FinalizeImpl");
            DisconnectReason disconnectReason;

            switch (_state)
            {
                case NetworkState.None:
                    return LdnResult.Success;
                case NetworkState.AccessPoint:
                    {
                        CloseAccessPointImpl();

                        break;
                    }
                case NetworkState.AccessPointCreated:
                    {
                        if (isCausedBySystem)
                        {
                            disconnectReason = DisconnectReason.DestroyedBySystem;
                        }
                        else
                        {
                            disconnectReason = DisconnectReason.DestroyedByUser;
                        }

                        DestroyNetworkImpl(disconnectReason);

                        break;
                    }
                case NetworkState.Station:
                    {
                        CloseStationImpl();

                        break;
                    }
                case NetworkState.StationConnected:
                    {
                        if (isCausedBySystem)
                        {
                            disconnectReason = DisconnectReason.DisconnectedBySystem;
                        }
                        else
                        {
                            disconnectReason = DisconnectReason.DisconnectedByUser;
                        }

                        DisconnectImpl(disconnectReason);

                        break;
                    }
            }

            SetState(NetworkState.None);

            NetworkClient?.Dispose();
            NetworkClient = null;

            return LdnResult.Success;
        }
        
        [CmifCommand(402)]
        // Initialize(u32 version, pid)
        public LdnResult InitializeWithVersion(int version, [ClientProcessId] ulong pid, ulong pidPlaceholder)
        {
            return InitializeImpl(pid, NifmRequestID, version);
        }

        public LdnResult InitializeImpl(ulong pid, int nifmRequestId, int version = 0)
        {
            _pid = pid;
            
            LdnResult resultCode = LdnResult.InvalidArgument;

            if (nifmRequestId <= 255)
            {
                if (_state != NetworkState.Initialized)
                {
                    // NOTE: Service calls nn::ldn::detail::NetworkInterfaceManager::NetworkInterfaceMonitor::Initialize() with nifmRequestId as argument,
                    //       then it stores the result code of it in a global variable. Since we use our own implementation, we can just check the connection
                    //       and return related error codes.
                    if (System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
                    {
                        MultiplayerMode mode = Device.Current.Config.MultiplayerMode;

                        Logger.Info?.PrintMsg(LogClass.ServiceLdn, $"Initializing with multiplayer mode: {mode}");

                        switch (mode)
                        {
                            case MultiplayerMode.LdnRyu:
                                try
                                {
                                    string ldnServer = Device.Current.Config.MultiplayerLdnServer
                                                       ?? throw new InvalidOperationException("Cannot initialize RyuLDN with a null Multiplayer server.");

                                    if (!IPAddress.TryParse(ldnServer, out IPAddress ipAddress))
                                    {
                                        ipAddress = Dns.GetHostEntry(ldnServer).AddressList[0];
                                    }

                                    NetworkClient = new LdnMasterProxyClient(ipAddress.ToString(), SharedConstants.LanPlayPort);
                                }
                                catch (Exception ex)
                                {
                                    Logger.Error?.Print(LogClass.ServiceLdn, "Could not locate RyuLDN server. Defaulting to stubbed wireless.");
                                    Logger.Error?.Print(LogClass.ServiceLdn, ex.Message);
                                    NetworkClient = new LdnDisabledClient();
                                }

                                break;
                            case MultiplayerMode.LdnMitm:
                                NetworkClient = new LdnMitmClient();
                                break;
                            case MultiplayerMode.Disabled:
                                NetworkClient = new LdnDisabledClient();
                                break;
                        }

                        using ArpApi arp = new();
                        arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);
                        arp.GetApplicationControlProperty(out ApplicationControlProperty controlProperty, applicationInstanceId);
                        NetworkClient.SetGameVersion(controlProperty.DisplayVersion.AsSpan());

                        resultCode = LdnResult.Success;
                        _nifmResultCode = resultCode;

                        SetState(NetworkState.Initialized);
                    }
                    else
                    {
                        // NOTE: Service returns different LdnResult here related to the nifm ResultCode.
                        resultCode = LdnResult.DeviceDisabled;
                        _nifmResultCode = resultCode;
                    }
                }
            }

            Logger.NetLog?.PrintMsg(LogClass.ServiceLdn, $"InitializeImpl: resultCode = {resultCode}");
            return resultCode;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _stateChangeEvent);
            
                _station?.Dispose();
                _station = null;

                _accessPoint?.Dispose();
                _accessPoint = null;

                NetworkClient?.DisconnectAndStop();
                NetworkClient = null;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
