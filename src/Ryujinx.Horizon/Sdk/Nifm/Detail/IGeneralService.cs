using Ryujinx.Horizon.Sdk.Nifm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Nifm.Detail
{
    interface IGeneralService : IServiceObject
    {
        public NifmResult GetClientId(Span<int> clientIdBuffer);
        public NifmResult CreateRequest(uint version, out IRequest request);
        public NifmResult GetCurrentNetworkProfile(Span<NetworkProfileData> profileBuffer);
        public NifmResult GetCurrentIpAddress(out IpV4Address address);
        public NifmResult GetCurrentIpConfigInfo(out IpAddressSetting ipAddressSetting, out DnsSetting dnsSetting);
        public NifmResult GetInternetConnectionStatus(out InternetConnectionStatus status);
        public NifmResult IsAnyInternetRequestAccepted(Span<int> clientIdBuffer, out bool isAnyAccepted);
    }
}
