using Ryujinx.Common.Configuration;
using Ryujinx.Common.Logging;
using Ryujinx.Common.Utilities;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Nifm;
using Ryujinx.Horizon.Sdk.Nifm.Detail;
using Ryujinx.Horizon.Sdk.Nifm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Net.NetworkInformation;

namespace Ryujinx.Horizon.Services.NetworkInterface.Ipc
{
    partial class GeneralService : IGeneralService, IDisposable
    {
        private readonly GeneralServiceDetail _generalServiceDetail;

        private IPInterfaceProperties _targetPropertiesCache = null;
        private UnicastIPAddressInformation _targetAddressInfoCache = null;
        private string _cacheChosenInterface = null;

        public GeneralService()
        {
            _generalServiceDetail = new GeneralServiceDetail
            {
                ClientId = GeneralServiceManager.Count,
                IsAnyInternetRequestAccepted = !Device.Current.Config.DirtyHacks.IsEnabled(DirtyHack.NifmServiceDisableIsAnyInternetRequestAccepted), // NOTE: Why not accept any internet request?
            };

            NetworkChange.NetworkAddressChanged += LocalInterfaceCacheHandler;

            GeneralServiceManager.Add(_generalServiceDetail);
        }

        [CmifCommand(1)]
        // GetClientId() -> buffer<nn::nifm::ClientId, 0x1a, 4>
        public NifmResult GetClientId([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x4)] Span<int> clientIdBuffer)
        {
            clientIdBuffer[0] = _generalServiceDetail.ClientId;

            return NifmResult.Success;
        }

        [CmifCommand(4)]
        // CreateRequest(u32 version) -> object<nn::nifm::detail::IRequest>
        public NifmResult CreateRequest(uint version, out IRequest request)
        {
            request = new Request(version);

            // Doesn't occur in our case.
            // return ResultCode.ObjectIsNull;

            Logger.Stub?.PrintStub(LogClass.ServiceNifm, new { version });

            return NifmResult.Success;
        }

        [CmifCommand(5)]
        // GetCurrentNetworkProfile() -> buffer<nn::nifm::detail::sf::NetworkProfileData, 0x1a, 0x17c>
        public NifmResult GetCurrentNetworkProfile([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x17C)] Span<NetworkProfileData> profileBuffer)
        {
            (IPInterfaceProperties interfaceProperties, UnicastIPAddressInformation unicastAddress) = GetLocalInterface();

            if (interfaceProperties == null || unicastAddress == null)
            {
                return NifmResult.NoInternetConnection;
            }

            Logger.Info?.Print(LogClass.ServiceNifm, $"Console's local IP is \"{unicastAddress.Address}\".");

            profileBuffer[0] = new NetworkProfileData
            {
                Uuid = Random.Shared.NextUInt128(),
            };

            profileBuffer[0].IpSettingData.IpAddressSetting = new IpAddressSetting(interfaceProperties, unicastAddress);
            profileBuffer[0].IpSettingData.DnsSetting = new DnsSetting(interfaceProperties);

            "RyujinxNetwork"u8.CopyTo(profileBuffer[0].Name.AsSpan());

            return NifmResult.Success;
        }

        [CmifCommand(12)]
        // GetCurrentIpAddress() -> nn::nifm::IpV4Address
        public NifmResult GetCurrentIpAddress(out IpV4Address address)
        {
            address = default;
            
            (_, UnicastIPAddressInformation unicastAddress) = GetLocalInterface();

            if (unicastAddress == null)
            {
                return NifmResult.NoInternetConnection;
            }

            address = new IpV4Address(unicastAddress.Address);

            Logger.Info?.Print(LogClass.ServiceNifm, $"Console's local IP is \"{unicastAddress.Address}\".");

            return NifmResult.Success;
        }

        [CmifCommand(15)]
        // GetCurrentIpConfigInfo() -> (nn::nifm::IpAddressSetting, nn::nifm::DnsSetting)
        public NifmResult GetCurrentIpConfigInfo(out IpAddressSetting ipAddressSetting, out DnsSetting dnsSetting)
        {
            ipAddressSetting = default;
            dnsSetting = default;
            
            (IPInterfaceProperties interfaceProperties, UnicastIPAddressInformation unicastAddress) = GetLocalInterface();

            if (interfaceProperties == null || unicastAddress == null)
            {
                return NifmResult.NoInternetConnection;
            }

            Logger.Info?.Print(LogClass.ServiceNifm, $"Console's local IP is \"{unicastAddress.Address}\".");

            ipAddressSetting = new IpAddressSetting(interfaceProperties, unicastAddress);
            dnsSetting = new DnsSetting(interfaceProperties);

            return NifmResult.Success;
        }

        [CmifCommand(18)]
        // GetInternetConnectionStatus() -> nn::nifm::detail::sf::InternetConnectionStatus
        public NifmResult GetInternetConnectionStatus(out InternetConnectionStatus status)
        {
            status = default;
            
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
            {
                return NifmResult.NoInternetConnection;
            }

            status = new InternetConnectionStatus
            {
                Type = InternetConnectionType.WiFi,
                WifiStrength = 3,
                State = InternetConnectionState.Connected,
            };

            return NifmResult.Success;
        }

        [CmifCommand(21)]
        // IsAnyInternetRequestAccepted(buffer<nn::nifm::ClientId, 0x19, 4>) -> bool
        public NifmResult IsAnyInternetRequestAccepted(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x4)] Span<int> clientIdBuffer, 
            out bool isAnyAccepted)
        {
            isAnyAccepted = GeneralServiceManager.Get(clientIdBuffer[0]).IsAnyInternetRequestAccepted;

            return NifmResult.Success;
        }

        private (IPInterfaceProperties, UnicastIPAddressInformation) GetLocalInterface()
        {
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
            {
                return (null, null);
            }

            string chosenInterface = Device.Current.System.Config.MultiplayerLanInterfaceId;

            if (_targetPropertiesCache == null || _targetAddressInfoCache == null || _cacheChosenInterface != chosenInterface)
            {
                _cacheChosenInterface = chosenInterface;

                (_targetPropertiesCache, _targetAddressInfoCache) = NetworkHelpers.GetLocalInterface(chosenInterface);
            }

            return (_targetPropertiesCache, _targetAddressInfoCache);
        }

        private void LocalInterfaceCacheHandler(object sender, EventArgs e)
        {
            Logger.Info?.Print(LogClass.ServiceNifm, "NetworkAddress changed, invalidating cached data.");

            _targetPropertiesCache = null;
            _targetAddressInfoCache = null;
        }

        protected virtual void Dispose(bool isDisposing)
        {
            if (isDisposing)
            {
                NetworkChange.NetworkAddressChanged -= LocalInterfaceCacheHandler;

                GeneralServiceManager.Remove(_generalServiceDetail.ClientId);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
